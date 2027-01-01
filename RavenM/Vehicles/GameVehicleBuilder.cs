using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MapEditor;
using RavenM.Cities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RavenM.Vehicles
{
    /// <summary>
    /// How a gun of one of our vehicles behaves.
    /// </summary>
    public class GunSetup
    {
        public GunKind Kind;
        /// <summary>To both sides, in degrees. 0 if it can turn all around.</summary>
        public float Turn;
        public float Up = 35f, Down = 10f;
        /// <summary>In degrees per second. 0 if it follows the mouse directly.</summary>
        public float Speed;
    }

    public enum GunKind
    {
        MachineGun,
        /// <summary>Shoots fast, against boats and light vehicles</summary>
        Cannon,
        /// <summary>A big gun on a ship</summary>
        Ship,
        /// <summary>The main guns of a battleship</summary>
        Heavy,
        /// <summary>Shoots far and high</summary>
        Artillery,
    }

    /// <summary>
    /// Turns a model into a prefab. Sounds, particles, shots and cameras come from the game's own vehicles.
    /// </summary>
    public class GameVehicleBuilder
    {
        private const int LAYER = 12;

        private readonly ActorManager manager;
        private readonly Transform shelf;
        private readonly Material paint, team;
        private readonly Dictionary<int, Vector2> colors = new Dictionary<int, Vector2>();
        private readonly Dictionary<GunKind, MountedWeapon> donors = new Dictionary<GunKind, MountedWeapon>();
        private readonly Dictionary<GunKind, GameObject> shells = new Dictionary<GunKind, GameObject>();
        /// <summary>The shells of the artillery, from slow to fast</summary>
        private GameObject[] charges = new GameObject[0];
        private readonly Camera donorCamera;

        // The vehicle that is being built
        private VehicleModel model;
        private GameObject root;
        private Transform[] parts, mounts;

        public GameVehicleBuilder(ActorManager manager)
        {
            this.manager = manager;
            // Nothing on it wakes up, because it is inactive.
            var holder = new GameObject("RavenM Vehicles");
            holder.SetActive(false);
            Object.DontDestroyOnLoad(holder);
            shelf = holder.transform;

            paint = CreateMaterial("RavenM Vehicles");
            paint.mainTexture = CreatePalette();
            team = CreateMaterial("RavenM Vehicles Team");
            team.color = Color.gray;

            donorCamera = Donors().SelectMany(x => x.seats).Select(x => x.camera).FirstOrDefault(x => x != null && x.targetTexture == null);
            FindGuns();
        }

        #region Parts of the game's vehicles

        private Vehicle Donor(VehicleSpawner.VehicleSpawnType type)
        {
            int index = (int)type;
            var prefab = index < manager.defaultVehiclePrefabs.Length ? manager.defaultVehiclePrefabs[index] : null;
            return prefab == null ? null : prefab.GetComponent<Vehicle>();
        }

        private IEnumerable<Vehicle> Donors(params VehicleSpawner.VehicleSpawnType[] first)
        {
            return first.Concat(VehicleSpawner.ALL_VEHICLE_TYPES).Distinct().Select(Donor).Where(x => x != null);
        }

        private static IEnumerable<MountedWeapon> Guns(IEnumerable<Vehicle> vehicles)
        {
            return vehicles.SelectMany(x => x.seats).SelectMany(x => x.weapons).Where(x => x != null && x.configuration.projectilePrefab != null
                && x.configuration.projectilePrefab.GetComponent<Projectile>() != null);
        }

        private void FindGuns()
        {
            Projectile Shot(MountedWeapon x) => x.configuration.projectilePrefab.GetComponent<Projectile>();
            bool IsShell(MountedWeapon x) => Shot(x).GetType() == typeof(ExplodingProjectile);

            var ground = Guns(Donors(VehicleSpawner.VehicleSpawnType.JeepMachineGun, VehicleSpawner.VehicleSpawnType.Rhib, VehicleSpawner.VehicleSpawnType.AttackBoat)).ToList();
            donors[GunKind.MachineGun] = ground.FirstOrDefault(x => x.configuration.auto && Shot(x).GetType() == typeof(Projectile)) ?? ground.FirstOrDefault();
            var big = Guns(Donors(VehicleSpawner.VehicleSpawnType.Tank, VehicleSpawner.VehicleSpawnType.Apc, VehicleSpawner.VehicleSpawnType.AttackBoat)).ToList();
            var tank = big.FirstOrDefault(x => IsShell(x) && !x.configuration.auto) ?? big.FirstOrDefault(IsShell) ?? donors[GunKind.MachineGun];
            donors[GunKind.Ship] = donors[GunKind.Heavy] = donors[GunKind.Artillery] = tank;
            var fast = Guns(Donors(VehicleSpawner.VehicleSpawnType.Apc, VehicleSpawner.VehicleSpawnType.AttackBoat)).ToList();
            donors[GunKind.Cannon] = fast.FirstOrDefault(x => IsShell(x) && x.configuration.auto) ?? fast.FirstOrDefault(x => x.configuration.auto && !(Shot(x) is TargetSeekingMissile)) ?? donors[GunKind.MachineGun];

            shells[GunKind.Ship] = CreateShell("RavenM Ship Shell", tank, 190f, 1.5f, 1.3f);
            shells[GunKind.Heavy] = CreateShell("RavenM Battleship Shell", tank, 205f, 2.2f, 2.1f);
            if (shells[GunKind.Heavy] != null)
                shells[GunKind.Heavy].GetComponent<Projectile>().configuration.damage *= 1.6f;
            var cannon = donors[GunKind.Cannon];
            if (cannon != null)
            {
                var shot = Shot(cannon).configuration;
                var shell = CreateShell("RavenM Ship Cannon Shell", cannon, shot.speed, 1f, 1f, shot.gravityMultiplier);
                shells[GunKind.Cannon] = shell;
                // Some guns of the game only hurt people, which would do nothing to a boat.
                var projectile = shell.GetComponent<Projectile>();
                if (!IsShell(cannon))
                {
                    projectile.autoAssignArmorDamage = false;
                    projectile.armorDamage = Vehicle.ArmorRating.HeavyArms;
                }
            }
            // Everyone knows from the name of the shell how fast it is.
            charges = Enumerable.Range(0, ArtilleryGun.CHARGES)
                .Select(x => CreateShell($"RavenM Artillery Shell {x + 1}", tank, ArtilleryGun.SpeedOf(x), 2f, 1.5f, ArtilleryGun.GRAVITY)).ToArray();
            shells[GunKind.Artillery] = charges.Last();
            foreach (var donor in donors)
                Plugin.logger.LogInfo($"{donor.Key} is made from {(donor.Value == null ? "nothing" : donor.Value.name)}");
        }

        /// <summary>
        /// A stronger and slower version of a tank's shell, which flies in an arc.
        /// </summary>
        private GameObject CreateShell(string name, MountedWeapon donor, float speed, float range, float damage, float gravity = 1f)
        {
            if (donor == null)
                return null;
            var shell = Object.Instantiate(donor.configuration.projectilePrefab, shelf);
            shell.name = name;
            // This one is tagged under its own name.
            if (shell.TryGetComponent(out PrefabTag tag))
                Object.DestroyImmediate(tag);
            var projectile = shell.GetComponent<Projectile>();
            projectile.configuration.speed = speed;
            projectile.configuration.gravityMultiplier = gravity;
            projectile.configuration.lifetime = 30f;
            projectile.configuration.inheritVelocity = false;
            if (projectile is ExplodingProjectile exploding)
            {
                exploding.explosionConfiguration.damageRange *= range;
                exploding.explosionConfiguration.balanceRange *= range;
                exploding.explosionConfiguration.damage *= damage;
            }
            IngameNetManager.TagPrefab(shell);
            return shell;
        }

        /// <summary>
        /// How much one hit of a shell does.
        /// </summary>
        private float DamageOf(GunKind kind)
        {
            return Mathf.Max(100f, HitOf(kind));
        }

        private float HitOf(GunKind kind)
        {
            var projectile = shells.TryGetValue(kind, out var shell) && shell != null ? shell.GetComponent<Projectile>() : null;
            if (projectile == null)
                return 500f;
            float damage = projectile.configuration.damage + (projectile is ExplodingProjectile exploding ? exploding.explosionConfiguration.damage : 0f);
            return damage;
        }

        /// <summary>
        /// How much stronger a ship's gun has to be against small boats, so that it needs about this many hits to sink an attack boat.
        /// </summary>
        private float StrengthAgainstBoats(GunKind kind, float hits)
        {
            var boat = Donor(VehicleSpawner.VehicleSpawnType.AttackBoat);
            return boat == null ? 1f : Mathf.Clamp(boat.maxHealth / hits / Mathf.Max(1f, HitOf(kind) * boat.GetDamageMultiplier(Vehicle.ArmorRating.HeavyArms)), 1f, 20f);
        }

        private static AudioSource CopySound(AudioSource source, GameObject target)
        {
            if (source == null)
                return null;
            var copy = target.TryGetComponent(out AudioSource existing) ? existing : target.AddComponent<AudioSource>();
            copy.clip = source.clip;
            copy.volume = source.volume;
            copy.pitch = source.pitch;
            copy.loop = source.loop;
            copy.playOnAwake = source.playOnAwake;
            copy.priority = source.priority;
            copy.spatialBlend = source.spatialBlend;
            copy.dopplerLevel = source.dopplerLevel;
            copy.rolloffMode = source.rolloffMode;
            copy.minDistance = source.minDistance;
            copy.maxDistance = source.maxDistance;
            if (source.rolloffMode == AudioRolloffMode.Custom)
                copy.SetCustomCurve(AudioSourceCurveType.CustomRolloff, source.GetCustomCurve(AudioSourceCurveType.CustomRolloff));
            copy.outputAudioMixerGroup = source.outputAudioMixerGroup;
            return copy;
        }

        private AudioSource CopySound(AudioSource source, string name)
        {
            return source == null ? null : CopySound(source, Child(name, root.transform, Vector3.zero).gameObject);
        }

        private static ParticleSystem CopyParticles(ParticleSystem source, Transform parent, Vector3 position, float scale)
        {
            // Some are on a part of the vehicle that we don't want.
            if (source == null || source.GetComponentInChildren<Vehicle>(true) != null || source.GetComponentInChildren<MeshRenderer>(true) != null
                || source.GetComponentInChildren<Seat>(true) != null || source.GetComponentInChildren<Weapon>(true) != null)
                return null;
            var copy = Object.Instantiate(source.gameObject, parent);
            copy.transform.localPosition = position;
            copy.transform.localScale = source.transform.lossyScale * scale;
            copy.SetActive(true);
            return copy.GetComponent<ParticleSystem>();
        }

        /// <summary>
        /// The same particles at several spots. They all start with the first one.
        /// </summary>
        private ParticleSystem CopyParticles(ParticleSystem source, float scale, params Vector3[] spots)
        {
            var first = CopyParticles(source, root.transform, spots[0], scale);
            if (first == null)
                return null;
            foreach (var spot in spots.Skip(1))
            {
                var other = CopyParticles(source, root.transform, spot, scale);
                other.transform.SetParent(first.transform, true);
            }
            return first;
        }

        private Camera CreateCamera(string name, Transform parent, Vector3 position, float pitch)
        {
            var at = Child(name, parent, position);
            var camera = at.gameObject.AddComponent<Camera>();
            if (donorCamera != null)
                camera.CopyFrom(donorCamera);
            else
                camera.nearClipPlane = 0.1f;
            // Copying moves it, too.
            at.localPosition = position;
            at.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            at.localScale = Vector3.one;
            camera.fieldOfView = 60f;
            camera.enabled = false;
            return camera;
        }

        #endregion

        #region Looks

        private static Material CreateMaterial(string name)
        {
            var shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = AssetTable.GetAllMaterials().Select(x => x.material).Where(x => x != null && x.shader != null)
                    .Select(x => x.shader).First(x => x.name.StartsWith("Standard") || x.name.Contains("Diffuse"));
            }
            var material = new Material(shader) { name = name, color = Color.white };
            if (material.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", 0f);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 0f);
            material.SetFloat("_GlossyReflections", 0f);
            material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            return material;
        }

        /// <summary>
        /// A small picture with one pixel for each color of all vehicles.
        /// </summary>
        private Texture2D CreatePalette()
        {
            const int SIZE = 16;
            var all = VehicleModels.Ids.SelectMany(x => VehicleModels.Find(x).Parts).SelectMany(x => x.Mesh.Colors.Concat(x.Details.Colors)).Where(x => x >= 0).Distinct().ToList();
            var pixels = new Color32[SIZE * SIZE];
            for (int i = 0; i < all.Count && i < pixels.Length; i++)
            {
                pixels[i] = new Color32((byte)(all[i] >> 16), (byte)(all[i] >> 8), (byte)all[i], 255);
                colors[all[i]] = new Vector2((i % SIZE + 0.5f) / SIZE, (i / SIZE + 0.5f) / SIZE);
            }
            // Smaller versions of it would mix its colors.
            var texture = new Texture2D(SIZE, SIZE, TextureFormat.RGBA32, false) { name = "RavenM Vehicles", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, anisoLevel = 0 };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Vector3 ToVector(V3 v) => new Vector3(v.X, v.Y, v.Z);

        private Transform Child(string name, Transform parent, Vector3 position)
        {
            var child = new GameObject(name) { layer = LAYER }.transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            return child;
        }

        private Renderer CreateLook(ModelMesh source, Transform part, string name, List<MaterialTarget> teamColors)
        {
            if (source.Triangles.Count == 0)
                return null;
            var mesh = new Mesh { name = $"{model.Id} {part.name} {name}" };
            mesh.SetVertices(source.Corners.Select(ToVector).ToList());
            mesh.SetNormals(source.Normals.Select(ToVector).ToList());
            mesh.SetUVs(0, source.Colors.Select(x => x >= 0 && colors.TryGetValue(x, out var uv) ? uv : Vector2.zero).ToList());

            // What has the color of the team needs a material of its own.
            var painted = new List<int>();
            var colored = new List<int>();
            for (int i = 0; i < source.Triangles.Count; i += 3)
                (source.Colors[source.Triangles[i]] == ModelBuilder.TEAM ? colored : painted).AddRange(source.Triangles.GetRange(i, 3));
            var lists = new List<(List<int> Triangles, Material Material)> { (painted, paint), (colored, team) }.Where(x => x.Triangles.Count > 0).ToList();
            mesh.subMeshCount = lists.Count;
            for (int i = 0; i < lists.Count; i++)
                mesh.SetTriangles(lists[i].Triangles, i);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);

            var look = Child(name, part, Vector3.zero).gameObject;
            look.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = look.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = lists.Select(x => x.Material).ToArray();
            if (colored.Count > 0)
                teamColors.Add(new MaterialTarget { targetRenderer = renderer, materialSlot = lists.Count - 1 });
            return renderer;
        }

        private void Looks(Vehicle vehicle)
        {
            var teamColors = new List<MaterialTarget>();
            List<Renderer> always = new List<Renderer>(), near = new List<Renderer>();
            for (int i = 0; i < parts.Length; i++)
            {
                var look = CreateLook(model.Parts[i].Mesh, parts[i], "Look", teamColors);
                if (look != null)
                    always.Add(look);
                var details = CreateLook(model.Parts[i].Details, parts[i], "Details", teamColors);
                if (details != null)
                {
                    details.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    near.Add(details);
                }
            }
            vehicle.teamColorMaterials = teamColors.ToArray();

            float size = Mathf.Max(model.Size.X, model.Size.Y, model.Size.Z);
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[]
            {
                // The part of the screen that it covers from as far away as its small things can still be seen.
                new LOD(Mathf.Min(0.9f, size * 0.87f / (60f + size * 2.5f)), always.Concat(near).ToArray()),
                new LOD(0.002f, always.ToArray()),
            });
            group.localReferencePoint = new Vector3(0f, model.Size.Y / 2f - model.Draft, 0f);
            group.size = size;
        }

        private void Solids()
        {
            foreach (var solid in model.Solids)
            {
                // All on the same object, because people who stand on it notice when the object below them changes.
                var target = parts[solid.Part].gameObject;
                if (solid.BoxSize.HasValue)
                {
                    var box = target.AddComponent<BoxCollider>();
                    box.size = ToVector(solid.BoxSize.Value);
                    box.center = ToVector(solid.BoxCenter);
                    continue;
                }
                var mesh = new Mesh { name = $"{model.Id} solid" };
                mesh.SetVertices(solid.Points.Select(ToVector).ToList());
                // The engine wraps a hull around the corners, but wants some faces.
                mesh.SetTriangles(Enumerable.Range(0, solid.Points.Length - 2).SelectMany(x => new[] { 0, x + 1, x + 2 }).ToList(), 0);
                var hull = target.AddComponent<MeshCollider>();
                hull.convex = true;
                hull.sharedMesh = mesh;
            }
        }

        #endregion

        #region Vehicle

        public GameObject Build(VehicleModel model)
        {
            this.model = model;
            root = new GameObject($"RavenM {model.Name}") { layer = LAYER };
            root.transform.SetParent(shelf, false);

            var body = root.AddComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            // Has to be before the vehicle, which looks at what this one prepares.
            var extras = root.AddComponent<VehicleExtras>();

            parts = new Transform[model.Parts.Count];
            mounts = new Transform[model.Parts.Count];
            for (int i = 0; i < parts.Length; i++)
            {
                var part = model.Parts[i];
                if (part.Parent < 0)
                {
                    parts[i] = mounts[i] = root.transform;
                    continue;
                }
                // The mount never moves, so turrets know where their front is.
                mounts[i] = Child(part.Name + " mount", parts[part.Parent], ToVector(part.Pivot));
                mounts[i].localRotation = Quaternion.Euler(0f, part.Yaw, 0f);
                parts[i] = Child(part.Name, mounts[i], Vector3.zero);
                parts[i].localRotation = Quaternion.Euler(-part.Pitch, 0f, 0f);
            }

            var vehicle = model.Draft > 0f ? Ship(body) : Car(body, extras);
            vehicle.name = model.Name;
            vehicle.disableOnDeath = new GameObject[0];
            vehicle.activateOnDeath = new GameObject[0];
            vehicle.targetLockPoint = Child("Target", root.transform, new Vector3(0f, model.Draft > 0f ? Mathf.Min(3f, model.Size.Y / 4f) : 1.4f, 0f));
            Looks(vehicle);
            Solids();
            Effects(vehicle);
            Extras(extras);
            foreach (var seat in model.Seats)
                vehicle.seats.Add(CreateSeat(seat));
            ChooseMainGuns();
            vehicle.vehicleInfo = new VehicleInfo(root, ModInformation.OfficialContent);
            return root;
        }

        private Vehicle Ship(Rigidbody body)
        {
            var boat = root.AddComponent<Boat>();
            var donor = Donor(VehicleSpawner.VehicleSpawnType.AttackBoat);
            bool isCraft = model.Id == VehicleModels.LANDING_CRAFT, isCarrier = model.Id == VehicleModels.AIRCRAFT_CARRIER, isConvoy = model.Id == VehicleModels.CONVOY_SHIP,
                isCruiser = model.Id == VehicleModels.CRUISER, isBattleship = model.Id == VehicleModels.BATTLESHIP;
            float length = model.Size.Z;

            // Lift grows with the depth of some spots and holds the ship where the model has its water line.
            const float GRAVITY = 9.81f;
            boat.floatDepth = isCraft ? 1.2f : isCarrier || isBattleship ? 6f : isCruiser ? 5f : 4f;
            boat.floatAcceleration = GRAVITY * 2f;
            boat.sinkingFloatAcceleration = GRAVITY * 0.9f;
            boat.sinkingMaxTorque = isCraft ? 1.5f : isCarrier ? 0.05f : isBattleship ? 0.07f : isCruiser ? 0.1f : 0.15f;
            float side = model.Size.X * (isCarrier ? 0.25f : 0.4f);
            boat.floatingSamplers = new[] { -0.4f, -0.14f, 0.14f, 0.38f }.SelectMany(z => new[] { -side, side }
                .Select(x => Child("Float", root.transform, new Vector3(x, -boat.floatDepth / 2f, z * length)))).ToArray();
            boat.stability = isCraft ? 0.5f : 1.5f;
            boat.requireDeepWater = !isCraft;

            body.mass = isCraft ? 9000f : isCarrier ? 400000f : isBattleship ? 350000f : isCruiser ? 160000f : 90000f;
            body.drag = isCraft ? 0.6f : isCarrier || isBattleship ? 0.25f : isCruiser ? 0.3f : 0.35f;
            body.angularDrag = isCraft ? 2f : isCarrier || isBattleship ? 8f : isCruiser ? 5f : 4f;
            float knots = isCraft ? 12f : isBattleship ? 9f : isCarrier || isConvoy ? 10f : isCruiser ? 13f : 15f;
            boat.speed = knots * body.drag;
            boat.reverseMultiplier = 0.5f;
            // Bots take it easy if this is below 1, so slow ships have more drag instead.
            boat.turnSpeed = isCraft ? 1.3f : isCarrier ? 1f : 1.1f;

            boat.targetType = isCraft && donor != null ? donor.targetType : Actor.TargetType.Armored;
            boat.armorDamagedBy = Vehicle.ArmorRating.HeavyArms;
            boat.smallArmsMultiplier = 0f;
            boat.heavyArmsMultiplier = isCraft ? 1f : 0.5f;
            boat.maxHealth = isCraft ? DamageOf(GunKind.Ship) * 1.5f : DamageOf(GunKind.Ship) * boat.heavyArmsMultiplier * (isCarrier ? 30f : isBattleship ? 36f : isCruiser ? 22f : isConvoy ? 7f : 14f);
            boat.crashDamageSpeedThrehshold = 7f;
            boat.crashDamageMultiplier = boat.maxHealth * 0.01f;

            boat.aiType = isCraft ? Vehicle.AiType.Transport : Vehicle.AiType.Roam;
            boat.aiUseStrategy = Vehicle.AiUseStrategy.FromAnySpawn;
            boat.driverHaltStrategy = Vehicle.DriverHaltStrategy.Never;
            boat.minCrewCount = isCraft ? 0 : 2;
            boat.avoidanceSize = isCraft ? new Vector2(3f, 8f) : isCarrier ? new Vector2(18f, 50f) : isBattleship ? new Vector2(13f, 45f) : isCruiser ? new Vector2(9f, 36f) : new Vector2(7f, 30f);
            boat.pathingRadius = isCraft ? 3f : isCarrier || isBattleship ? 14f : isCruiser ? 10f : 8f;
            // Below the decks, so that it only hits swimmers.
            boat.ramSize = new Vector3(model.Size.X * (isCarrier ? 0.25f : 0.42f), 0.4f, length * 0.42f);
            boat.ramOffset = new Vector3(0f, -0.5f, 0f);
            return boat;
        }

        private Vehicle Car(Rigidbody body, VehicleExtras extras)
        {
            var car = root.AddComponent<ArcadeCar>();
            var donor = Donor(VehicleSpawner.VehicleSpawnType.Tank) ?? Donor(VehicleSpawner.VehicleSpawnType.Apc);
            body.mass = 12000f;
            extras.centerOfMass = new Vector3(0f, 0.8f, 0f);
            extras.hasCenterOfMass = true;

            car.tankTurning = true;
            car.acceleration = 6f;
            car.reverseAcceleration = 4f;
            car.topSpeed = 11f;
            car.groundDrag = 0.5f;
            car.groundAngularDrag = 4f;
            car.baseTurnTorque = 4f;
            car.speedTurnTorque = 0.05f;
            car.slideDrag = 6f;
            car.brakeDrag = 2f;
            car.driftByBrake = false;
            car.accelerationTipAmount = 0.1f;
            car.frictionTipAmount = 0f;
            car.airAngularDrag = 0.5f;

            // Six springs hold it up when each is pressed by 30 percent.
            const float HEIGHT = 0.5f, RADIUS = 0.4f, LOAD = 0.3f;
            foreach (float x in new[] { -1.28f, 1.28f })
            {
                foreach (float z in new[] { 2.3f, 0f, -2.3f })
                {
                    var wheel = Child("Spring", root.transform, new Vector3(x, (HEIGHT + RADIUS) * (1f - LOAD) - HEIGHT, z)).gameObject.AddComponent<CarWheel>();
                    wheel.suspensionHeight = HEIGHT;
                    wheel.wheelRadius = RADIUS;
                    wheel.suspensionAcceleration = 9.81f / (6f * LOAD);
                    wheel.suspensionDrag = 200f;
                    wheel.rotate = false;
                }
            }

            if (donor != null)
            {
                car.targetType = donor.targetType;
                car.armorDamagedBy = donor.armorDamagedBy;
                car.smallArmsMultiplier = donor.smallArmsMultiplier;
                car.heavyArmsMultiplier = donor.heavyArmsMultiplier;
                car.maxHealth = donor.maxHealth * 0.6f;
                car.crashDamageSpeedThrehshold = Mathf.Max(6f, donor.crashDamageSpeedThrehshold);
                car.crashDamageMultiplier = donor.crashDamageMultiplier;
            }
            car.aiType = Vehicle.AiType.Capture;
            car.driverHaltStrategy = Vehicle.DriverHaltStrategy.MountedWeaponsOnly;
            car.minCrewCount = 2;
            car.avoidanceSize = new Vector2(1.8f, 3.6f);
            car.pathingRadius = donor != null ? donor.pathingRadius : 3f;
            car.ramSize = new Vector3(1.4f, 0.6f, 3f);
            car.ramOffset = new Vector3(0f, 1f, 0f);
            return car;
        }

        /// <summary>
        /// Smoke, fire, and sounds.
        /// </summary>
        private void Effects(Vehicle vehicle)
        {
            bool isShip = model.Draft > 0f;
            var donor = Donor(isShip ? VehicleSpawner.VehicleSpawnType.AttackBoat : VehicleSpawner.VehicleSpawnType.Tank) ?? Donors().First();
            float length = model.Size.Z, scale = length > 50f ? 2.5f : 1f;
            // On top of what people see first: the houses of the big ships, and the engine of the others
            Vector3 smoke = model.Id == VehicleModels.DESTROYER ? new Vector3(0f, 9f, -8f)
                : model.Id == VehicleModels.CRUISER ? new Vector3(0f, 15f, -5.5f)
                : model.Id == VehicleModels.BATTLESHIP ? new Vector3(0f, 20f, -3f)
                : model.Id == VehicleModels.AIRCRAFT_CARRIER ? new Vector3(17f, 20f, 6f)
                : model.Id == VehicleModels.CONVOY_SHIP ? new Vector3(1.3f, 11.6f, -27.2f)
                : isShip ? new Vector3(0f, 2f, -length * 0.35f) : new Vector3(0.75f, 1.8f, 1.35f);
            float deck = model.Id == VehicleModels.AIRCRAFT_CARRIER ? 13f : model.Id == VehicleModels.CRUISER || model.Id == VehicleModels.BATTLESHIP ? 8.5f : model.Id == VehicleModels.DESTROYER || model.Id == VehicleModels.CONVOY_SHIP ? 4.5f : 1.5f;
            var spots = length > 50f ? new[] { 0f, 0.3f, -0.3f, 0.15f, -0.15f }.Select(x => new Vector3(0f, deck, x * length)).ToArray() : new[] { new Vector3(0f, deck, 0f) };

            T First<T>(Func<Vehicle, T> get) where T : Object => new[] { donor }.Concat(Donors()).Select(get).FirstOrDefault(x => x != null);
            ParticleSystem Particles(Func<Vehicle, ParticleSystem> get, params Vector3[] at)
            {
                foreach (var source in new[] { donor }.Concat(Donors()).Select(get))
                {
                    var copy = CopyParticles(source, scale, at);
                    if (copy != null)
                        return copy;
                }
                return null;
            }

            vehicle.smokeParticles = Particles(x => x.smokeParticles, smoke);
            vehicle.fireParticles = Particles(x => x.fireParticles, smoke);
            vehicle.deathParticles = Particles(x => x.deathParticles, spots);
            vehicle.deathSound = CopySound(First(x => x.deathSound), "Death Sound");
            vehicle.impactAudio = CopySound(First(x => x.impactAudio), "Impact Sound");
            vehicle.heavyDamageAudio = CopySound(First(x => x.heavyDamageAudio), "Damage Sound");
            vehicle.fireAlarmSound = CopySound(First(x => x.fireAlarmSound), "Fire Alarm");
            vehicle.burnTime = donor.burnTime;
            vehicle.blip = donor.blip;
            vehicle.blipScale = donor.blipScale * (length > 50f ? 1.6f : 1f);
            vehicle.defaultTier = donor.defaultTier;

            var engine = CopySound(donor.GetComponent<AudioSource>(), root);
            if (engine != null && length > 50f)
            {
                engine.pitch *= 0.6f;
                engine.minDistance = Mathf.Max(engine.minDistance, 20f);
                engine.maxDistance = Mathf.Max(engine.maxDistance, 300f);
            }
            vehicle.engine = new Vehicle.Engine { powerGainSpeed = donor.engine.powerGainSpeed, pitchGainSpeed = donor.engine.pitchGainSpeed };
        }

        private void Extras(VehicleExtras extras)
        {
            bool isShip = model.Draft > 0f;
            extras.halfSize = ToVector(model.Size) / 2f;
            extras.isShip = isShip;
            extras.draft = model.Draft;
            extras.isBig = model.Size.Z > 50f;
            extras.isSupply = model.Id == VehicleModels.CONVOY_SHIP;
            extras.strength = model.Id == VehicleModels.BATTLESHIP ? 3.4f : model.Id == VehicleModels.CRUISER ? 1.8f : 1f;
            extras.boardingDistance = VehicleModels.BOARDING_DISTANCE;
            extras.deckHeight = model.Id == VehicleModels.AIRCRAFT_CARRIER ? AircraftCarrier.DECK_Y : 0f;
            extras.boardingSpots = model.BoardingSpots.Select(ToVector).ToArray();
            extras.planeSpots = model.PlaneSpots.Select(ToVector).ToArray();
            extras.hasTakeoff = model.TakeoffStart.HasValue;
            if (model.TakeoffStart.HasValue)
                extras.takeoffStart = ToVector(model.TakeoffStart.Value);

            List<Transform> turning = new List<Transform>(), wheels = new List<Transform>();
            var radii = new List<float>();
            for (int i = 0; i < parts.Length; i++)
            {
                string name = model.Parts[i].Name;
                if (name == "ramp")
                {
                    extras.ramp = parts[i];
                    extras.rampClosed = model.Parts[i].Pitch;
                }
                else if (name.StartsWith("radar"))
                {
                    turning.Add(parts[i]);
                }
                else if (name.StartsWith("wheel"))
                {
                    wheels.Add(parts[i]);
                    radii.Add(model.Parts[i].Mesh.Corners.Max(c => Math.Abs(c.Y)));
                }
            }
            extras.radars = turning.ToArray();
            extras.wheels = wheels.ToArray();
            extras.wheelRadii = radii.ToArray();

            if (model.Id == VehicleModels.AIRCRAFT_CARRIER)
                Runway(extras);
        }

        /// <summary>
        /// The wheels of planes only notice what is on the layer of the ground, so the flight deck has a second surface for them.
        /// </summary>
        private void Runway(VehicleExtras extras)
        {
            var runway = Child("Runway", root.transform, Vector3.zero).gameObject;
            foreach (var area in AircraftCarrier.Runway)
            {
                var box = runway.AddComponent<BoxCollider>();
                box.size = new Vector3(area.Right - area.Left, 0.3f, area.Front - area.Back);
                box.center = new Vector3((area.Left + area.Right) / 2f, AircraftCarrier.DECK_Y - 0.145f, (area.Back + area.Front) / 2f);
            }
            extras.runway = runway;
            root.AddComponent<CarrierDeck>();
            root.AddComponent<CarrierPlanes>();
        }

        #endregion

        #region Seats and guns

        private Seat CreateSeat(ModelSeat source)
        {
            int part = source.Part;
            // Who sits inside a turret doesn't have to turn with it, so they always leave it on the side of the deck.
            var at = Child("Seat", source.IsEnclosed ? mounts[part] : parts[part], ToVector(source.Position));
            at.localRotation = Quaternion.Euler(0f, source.Yaw, 0f);
            var seat = at.gameObject.AddComponent<Seat>();
            // The bridge of a big ship has thick windows, or one rifle could stop the whole ship.
            seat.enclosed = source.IsEnclosed || source.Kind == ModelSeatKind.Driver && model.Size.Z > 50f;
            seat.animation = source.IsStanding ? Seat.SitAnimation.Standing : Seat.SitAnimation.Chair;
            seat.weapons = new MountedWeapon[0];
            seat.maxOccupantBalance = 200f;
            var exit = ToVector(source.Exit);
            if (model.Draft <= 0f)
                exit.y -= 1f;
            else if (Mathf.Abs(exit.y) < 0.03f)
                exit.y = 0.05f;
            seat.exitOffset = exit;

            // The game finds seats with a ray from the player's eyes.
            var donor = Donors().SelectMany(x => x.seats).Select(x => x.GetComponent<Collider>()).FirstOrDefault(x => x != null);
            BoxCollider Box(Vector3 size, Vector3 center)
            {
                var box = at.gameObject.AddComponent<BoxCollider>();
                box.isTrigger = donor == null || donor.isTrigger;
                box.size = size;
                box.center = center;
                return box;
            }
            if (source.IsEnclosed)
                Box(new Vector3(2.6f, 2.4f, 2.8f), new Vector3(0f, 1.2f, 0.3f));
            else
                Box(source.IsStanding ? new Vector3(0.9f, 1.9f, 0.9f) : new Vector3(1f, 1.2f, 1f), new Vector3(0f, source.IsStanding ? 0.95f : 0.6f, 0f));
            if (source.IsStanding)
                at.gameObject.AddComponent<VehicleStandingSeat>();

            switch (source.Kind)
            {
                case ModelSeatKind.Driver:
                    seat.type = Seat.Type.FreelookUnarmed;
                    seat.thirdPersonCamera = Behind(root.transform, new Vector3(0f, model.Size.Y * 0.5f, 0f), model.Size.Z);
                    if (source.IsEnclosed)
                        seat.camera = CreateCamera("Camera", at, new Vector3(0f, 1.35f, 0.4f), 0f);
                    break;
                case ModelSeatKind.Passenger:
                    seat.type = Seat.Type.FreelookArmed;
                    // Swimmers can climb on board all along the water line.
                    if (model.Draft > 0f && !root.GetComponentsInChildren<Seat>(true).Any(x => x != seat && x.type == Seat.Type.FreelookArmed))
                    {
                        float width = model.Id == VehicleModels.AIRCRAFT_CARRIER ? 26.6f : model.Size.X + 0.6f, high = model.Size.Z > 50f ? 2.5f : 0.9f;
                        var box = Box(new Vector3(width, high + 1.5f, model.Size.Z * 0.72f), Vector3.zero);
                        var middle = Quaternion.Inverse(at.localRotation) * (new Vector3(0f, (high - 1.5f) / 2f, -model.Size.Z * 0.08f) - at.localPosition);
                        box.center = middle;
                    }
                    break;
                default:
                    seat.type = Seat.Type.AlwaysLockedUnarmed;
                    Arm(seat, source);
                    break;
            }
            return seat;
        }

        /// <summary>
        /// The driver of a ship can use its largest guns.
        /// </summary>
        private void ChooseMainGuns()
        {
            var guns = root.GetComponentsInChildren<ShipGun>(true);
            if (guns.Length == 0)
                return;
            bool hasShells = guns.Any(x => x.isBig);
            foreach (var gun in guns)
                gun.isMain = gun.isBig == hasShells;
            root.AddComponent<ShipBattery>();
        }

        private Camera Behind(Transform parent, Vector3 middle, float length)
        {
            // Far enough away to see the whole vehicle. It turns with the view of the player.
            float distance = length * 0.55f + 5f;
            var camera = CreateCamera("Third Person Camera", Child("View", parent, middle), new Vector3(0f, distance * 0.3f, -distance), 8f);
            camera.gameObject.AddComponent<ThirdPersonCameraLook>().positionBobWeight = length > 50f ? 0f : 0.5f;
            return camera;
        }

        private GunSetup SetupOf(string turret)
        {
            bool isShip = model.Draft > 0f;
            if (model.Id == VehicleModels.MOBILE_ARTILLERY)
            {
                return turret == "turret" ? new GunSetup { Kind = GunKind.Artillery, Up = 68f, Down = 4f, Speed = 35f }
                    : new GunSetup { Kind = GunKind.MachineGun, Up = 50f, Down = 8f };
            }
            if (model.Id == VehicleModels.AIRCRAFT_CARRIER)
                return new GunSetup { Kind = GunKind.Cannon, Turn = 95f, Up = 30f, Down = 30f, Speed = 90f };
            if (model.Id == VehicleModels.DESTROYER && (turret == "gun_front" || turret == "gun_back"))
                return new GunSetup { Kind = GunKind.Ship, Turn = 140f, Up = 40f, Down = 12f, Speed = 55f };
            if (model.Id == VehicleModels.CRUISER || model.Id == VehicleModels.BATTLESHIP)
            {
                bool isBattleship = model.Id == VehicleModels.BATTLESHIP;
                if (turret == "gun_front" || turret == "gun_high" || turret == "gun_back")
                    return new GunSetup { Kind = isBattleship ? GunKind.Heavy : GunKind.Ship, Turn = turret == "gun_back" ? 130f : 138f, Up = 40f, Down = 12f, Speed = isBattleship ? 28f : 42f };
                if (turret.StartsWith("side"))
                    return new GunSetup { Kind = GunKind.Ship, Turn = 75f, Up = 40f, Down = 24f, Speed = 70f };
                if (turret.StartsWith("cannon"))
                    return new GunSetup { Kind = GunKind.Cannon, Turn = 95f, Up = 35f, Down = 34f, Speed = 120f };
            }
            if (model.Id == VehicleModels.DESTROYER && turret.StartsWith("cannon"))
                return new GunSetup { Kind = GunKind.Cannon, Turn = 100f, Up = 35f, Down = 32f, Speed = 120f };
            if (model.Id == VehicleModels.CONVOY_SHIP && turret.StartsWith("cannon"))
                return new GunSetup { Kind = GunKind.Cannon, Turn = 110f, Up = 40f, Down = 10f, Speed = 90f };
            return new GunSetup { Kind = GunKind.MachineGun, Turn = isShip ? 80f : 0f, Up = 45f, Down = isShip && model.Size.Z > 50f ? 35f : 20f };
        }

        private static readonly FieldInfo[] weaponFields = new[] { typeof(Weapon), typeof(MountedWeapon) }
            .SelectMany(x => x.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)).Where(x => !x.IsNotSerialized).ToArray();

        private static readonly MethodInfo clone = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>
        /// Gives a gunner a copy of one of the game's guns.
        /// </summary>
        private void Arm(Seat seat, ModelSeat source)
        {
            int turret = model.Parts.FindIndex(x => x.Name == source.Turret), gun = model.Parts.FindIndex(x => x.Name == source.Gun);
            var setup = SetupOf(source.Turret);
            bool isBig = setup.Kind == GunKind.Ship || setup.Kind == GunKind.Heavy || setup.Kind == GunKind.Artillery;
            // The barrels of a destroyer are as long as 1.
            var ends = model.Parts[gun].Muzzles;
            float size = setup.Kind == GunKind.Ship || setup.Kind == GunKind.Heavy ? Mathf.Max(1f, ends[0].Z / 6.1f) : 1f;

            // Above the gun, so that the barrel stays in the picture
            seat.camera = CreateCamera("Gun Camera", parts[gun], isBig ? new Vector3(0f, 0.95f, 0.2f) * size : setup.Kind == GunKind.Cannon ? new Vector3(0f, 0.6f, 0.1f) : new Vector3(0f, 0.24f, -0.55f), 0f);
            seat.thirdPersonCamera = CreateCamera("Third Person Camera", parts[turret], isBig ? new Vector3(0f, 4.5f, -11f) * size : new Vector3(0f, 2.4f, -5f), 8f);

            var donor = donors[setup.Kind];
            if (donor == null)
                return;
            var weapon = parts[gun].gameObject.AddComponent<MountedStabilizedTurret>();
            foreach (var field in weaponFields)
                field.SetValue(weapon, field.GetValue(donor));

            // Everything that belongs to the other vehicle
            weapon.thirdPersonTransform = null;
            weapon.cullInThirdPerson = new GameObject[0];
            weapon.reverbAudio = weapon.changeFireModeAudio = weapon.unholsterAudio = null;
            weapon.playerFireSound = null;
            weapon.arms = null;
            weapon.parentWeapon = null;
            weapon.useParentWeaponSightModes = false;
            weapon.renderTextureCamera = null;
            weapon.overrideCamera = null;
            weapon.aimCamera = seat.camera;
            weapon.fireClips = donor.fireClips ?? new AudioClip[0];
            weapon.displayName = model.Name;
            CopySound(donor.GetComponent<AudioSource>(), parts[gun].gameObject);
            if (donor.reloadAudio != null)
                weapon.reloadAudio = CopySound(donor.reloadAudio, Child("Reload Sound", parts[gun], Vector3.zero).gameObject);

            var setting = (Weapon.Configuration)clone.Invoke(donor.configuration, null);
            weapon.configuration = setting;
            var flash = donor.configuration.muzzles.Select(x => x == null ? null : x.GetComponentInChildren<ParticleSystem>(true)).FirstOrDefault(x => x != null);
            setting.muzzles = model.Parts[gun].Muzzles.Select(x =>
            {
                var muzzle = Child("Muzzle", parts[gun], ToVector(x));
                var copy = CopyParticles(flash, muzzle, Vector3.zero, isBig ? 1.3f * Mathf.Min(size, 1.6f) : 1f);
                if (copy != null)
                    copy.transform.localRotation = Quaternion.identity;
                return muzzle;
            }).ToArray();
            setting.optionalThirdPersonMuzzles = new Transform[0];
            setting.casingParticles = new ParticleSystem[0];
            setting.fireFromAllMuzzles = false;
            setting.scopeAimObject = null;
            setting.sightModes = new Weapon.SightMode[0];
            setting.applyHeat = false;
            setting.heatMaterial = new MaterialTarget();
            setting.overheatParticles = null;
            setting.overheatSound = null;
            setting.useChargeTime = false;
            setting.chargeSound = null;
            setting.advancedReload = false;
            setting.allowedReloads = new int[0];
            setting.forceAutoReload = true;
            setting.aimFov = isBig ? 20f : 35f;
            // There is nowhere at sea to get new shells.
            setting.spareAmmo = -2;
            // These are for boats and vehicles, not for planes.
            setting.effAir = Weapon.Effectiveness.No;
            setting.effAirFastMover = Weapon.Effectiveness.No;
            weapon.vehicleRigidbodyRecoilForce = setup.Kind == GunKind.Artillery ? 0.4f : 0f;

            if (isBig)
            {
                setting.projectilePrefab = shells[setup.Kind];
                setting.auto = false;
                // One shell for each barrel, shortly after each other. More barrels take longer to load.
                setting.ammo = Mathf.Max(1, ends.Count);
                setting.reloadTime = setup.Kind == GunKind.Artillery ? 6f : setup.Kind == GunKind.Heavy ? 10f : ends.Count > 1 ? 6.5f : 4f;
                setting.cooldown = 0.5f;
                setting.spread = 0.004f;
                setting.followupSpreadGain = 0f;
                setting.effectiveRange = setup.Kind == GunKind.Heavy ? 1100f : 900f;
                setting.effInfantry = Weapon.Effectiveness.Yes;
                setting.effInfantryGroup = Weapon.Effectiveness.Preferred;
                setting.effUnarmored = setting.effArmored = Weapon.Effectiveness.Preferred;
            }
            else if (setup.Kind == GunKind.Cannon)
            {
                setting.projectilePrefab = shells[GunKind.Cannon];
                setting.effectiveRange = Mathf.Max(setting.effectiveRange, 500f);
                setting.effInfantry = setting.effInfantryGroup = Weapon.Effectiveness.Yes;
                setting.effUnarmored = Weapon.Effectiveness.Preferred;
                setting.effArmored = Weapon.Effectiveness.Yes;
            }

            weapon.bearingTransform = parts[turret];
            weapon.pitchTransform = parts[gun];
            weapon.clampX = new MountedStabilizedTurret.Clamp { enabled = setup.Turn > 0f, min = -setup.Turn, max = setup.Turn };
            weapon.clampY = new MountedStabilizedTurret.Clamp { enabled = true, min = -setup.Up, max = setup.Down };
            weapon.useMaxTurnSpeed = setup.Speed > 0f;
            weapon.maxTurnSpeed = setup.Speed;
            seat.weapons = new MountedWeapon[] { weapon };

            var sight = parts[gun].gameObject.AddComponent<VehicleGunSight>();
            sight.weapon = weapon;
            sight.hasArc = isBig;

            if (setup.Kind == GunKind.Artillery && charges.All(x => x != null))
            {
                // It decides on its own when to stop, and doesn't shoot at what the gunner sees.
                setting.haltStrategy = Weapon.HaltStrategy.Never;
                var artillery = parts[gun].gameObject.AddComponent<ArtilleryGun>();
                artillery.weapon = weapon;
                artillery.charges = charges;
            }
            if (setup.Kind == GunKind.Ship || setup.Kind == GunKind.Heavy || setup.Kind == GunKind.Cannon)
            {
                var gunOfShip = parts[gun].gameObject.AddComponent<ShipGun>();
                gunOfShip.weapon = weapon;
                gunOfShip.isBig = isBig;
                gunOfShip.isHeavy = setup.Kind == GunKind.Heavy;
                gunOfShip.boatDamage = StrengthAgainstBoats(setup.Kind, isBig ? 2f : 12f);
            }
        }

        #endregion
    }
}
