using System.Collections.Generic;

namespace MinecraftClient.Mapping.BlockPalettes
{
    public class Palette263 : BlockPalette
    {
        private static readonly Dictionary<int, Material> materials = new();

        static Palette263()
        {
            materials[0] = Material.Air;
            materials[1] = Material.Stone;
            materials[2] = Material.Granite;
            materials[3] = Material.PolishedGranite;
            materials[4] = Material.Diorite;
            materials[5] = Material.PolishedDiorite;
            materials[6] = Material.Andesite;
            materials[7] = Material.PolishedAndesite;
            for (int i = 8; i <= 9; i++)
                materials[i] = Material.GrassBlock;
            materials[10] = Material.Dirt;
            materials[11] = Material.CoarseDirt;
            for (int i = 12; i <= 13; i++)
                materials[i] = Material.Podzol;
            materials[14] = Material.Cobblestone;
            materials[15] = Material.OakPlanks;
            materials[16] = Material.SprucePlanks;
            materials[17] = Material.BirchPlanks;
            materials[18] = Material.JunglePlanks;
            materials[19] = Material.AcaciaPlanks;
            materials[20] = Material.CherryPlanks;
            materials[21] = Material.DarkOakPlanks;
            for (int i = 22; i <= 24; i++)
                materials[i] = Material.PaleOakWood;
            materials[25] = Material.PaleOakPlanks;
            materials[26] = Material.MangrovePlanks;
            materials[27] = Material.PoplarPlanks;
            materials[28] = Material.BambooPlanks;
            materials[29] = Material.BambooMosaic;
            for (int i = 30; i <= 31; i++)
                materials[i] = Material.OakSapling;
            for (int i = 32; i <= 33; i++)
                materials[i] = Material.SpruceSapling;
            for (int i = 34; i <= 35; i++)
                materials[i] = Material.BirchSapling;
            for (int i = 36; i <= 37; i++)
                materials[i] = Material.JungleSapling;
            for (int i = 38; i <= 39; i++)
                materials[i] = Material.AcaciaSapling;
            for (int i = 40; i <= 41; i++)
                materials[i] = Material.CherrySapling;
            for (int i = 42; i <= 43; i++)
                materials[i] = Material.DarkOakSapling;
            for (int i = 44; i <= 45; i++)
                materials[i] = Material.PaleOakSapling;
            for (int i = 46; i <= 85; i++)
                materials[i] = Material.MangrovePropagule;
            for (int i = 86; i <= 87; i++)
                materials[i] = Material.PoplarSapling;
            materials[88] = Material.Bedrock;
            for (int i = 89; i <= 104; i++)
                materials[i] = Material.Water;
            for (int i = 105; i <= 120; i++)
                materials[i] = Material.Lava;
            materials[121] = Material.Sand;
            for (int i = 122; i <= 125; i++)
                materials[i] = Material.SuspiciousSand;
            materials[126] = Material.RedSand;
            materials[127] = Material.Gravel;
            for (int i = 128; i <= 131; i++)
                materials[i] = Material.SuspiciousGravel;
            materials[132] = Material.GoldOre;
            materials[133] = Material.DeepslateGoldOre;
            materials[134] = Material.IronOre;
            materials[135] = Material.DeepslateIronOre;
            materials[136] = Material.CoalOre;
            materials[137] = Material.DeepslateCoalOre;
            materials[138] = Material.NetherGoldOre;
            for (int i = 139; i <= 141; i++)
                materials[i] = Material.OakLog;
            for (int i = 142; i <= 144; i++)
                materials[i] = Material.SpruceLog;
            for (int i = 145; i <= 147; i++)
                materials[i] = Material.BirchLog;
            for (int i = 148; i <= 150; i++)
                materials[i] = Material.JungleLog;
            for (int i = 151; i <= 153; i++)
                materials[i] = Material.AcaciaLog;
            for (int i = 154; i <= 156; i++)
                materials[i] = Material.CherryLog;
            for (int i = 157; i <= 159; i++)
                materials[i] = Material.DarkOakLog;
            for (int i = 160; i <= 162; i++)
                materials[i] = Material.PaleOakLog;
            for (int i = 163; i <= 165; i++)
                materials[i] = Material.MangroveLog;
            for (int i = 166; i <= 168; i++)
                materials[i] = Material.PoplarLog;
            for (int i = 169; i <= 170; i++)
                materials[i] = Material.MangroveRoots;
            for (int i = 171; i <= 173; i++)
                materials[i] = Material.MuddyMangroveRoots;
            for (int i = 174; i <= 176; i++)
                materials[i] = Material.BambooBlock;
            for (int i = 177; i <= 179; i++)
                materials[i] = Material.StrippedSpruceLog;
            for (int i = 180; i <= 182; i++)
                materials[i] = Material.StrippedBirchLog;
            for (int i = 183; i <= 185; i++)
                materials[i] = Material.StrippedJungleLog;
            for (int i = 186; i <= 188; i++)
                materials[i] = Material.StrippedAcaciaLog;
            for (int i = 189; i <= 191; i++)
                materials[i] = Material.StrippedCherryLog;
            for (int i = 192; i <= 194; i++)
                materials[i] = Material.StrippedDarkOakLog;
            for (int i = 195; i <= 197; i++)
                materials[i] = Material.StrippedPaleOakLog;
            for (int i = 198; i <= 200; i++)
                materials[i] = Material.StrippedOakLog;
            for (int i = 201; i <= 203; i++)
                materials[i] = Material.StrippedMangroveLog;
            for (int i = 204; i <= 206; i++)
                materials[i] = Material.StrippedPoplarLog;
            for (int i = 207; i <= 209; i++)
                materials[i] = Material.StrippedBambooBlock;
            for (int i = 210; i <= 212; i++)
                materials[i] = Material.OakWood;
            for (int i = 213; i <= 215; i++)
                materials[i] = Material.SpruceWood;
            for (int i = 216; i <= 218; i++)
                materials[i] = Material.BirchWood;
            for (int i = 219; i <= 221; i++)
                materials[i] = Material.JungleWood;
            for (int i = 222; i <= 224; i++)
                materials[i] = Material.AcaciaWood;
            for (int i = 225; i <= 227; i++)
                materials[i] = Material.CherryWood;
            for (int i = 228; i <= 230; i++)
                materials[i] = Material.DarkOakWood;
            for (int i = 231; i <= 233; i++)
                materials[i] = Material.MangroveWood;
            for (int i = 234; i <= 236; i++)
                materials[i] = Material.PoplarWood;
            for (int i = 237; i <= 239; i++)
                materials[i] = Material.StrippedOakWood;
            for (int i = 240; i <= 242; i++)
                materials[i] = Material.StrippedSpruceWood;
            for (int i = 243; i <= 245; i++)
                materials[i] = Material.StrippedBirchWood;
            for (int i = 246; i <= 248; i++)
                materials[i] = Material.StrippedJungleWood;
            for (int i = 249; i <= 251; i++)
                materials[i] = Material.StrippedAcaciaWood;
            for (int i = 252; i <= 254; i++)
                materials[i] = Material.StrippedCherryWood;
            for (int i = 255; i <= 257; i++)
                materials[i] = Material.StrippedDarkOakWood;
            for (int i = 258; i <= 260; i++)
                materials[i] = Material.StrippedPaleOakWood;
            for (int i = 261; i <= 263; i++)
                materials[i] = Material.StrippedMangroveWood;
            for (int i = 264; i <= 266; i++)
                materials[i] = Material.StrippedPoplarWood;
            for (int i = 267; i <= 294; i++)
                materials[i] = Material.OakLeaves;
            for (int i = 295; i <= 322; i++)
                materials[i] = Material.SpruceLeaves;
            for (int i = 323; i <= 350; i++)
                materials[i] = Material.BirchLeaves;
            for (int i = 351; i <= 378; i++)
                materials[i] = Material.JungleLeaves;
            for (int i = 379; i <= 406; i++)
                materials[i] = Material.AcaciaLeaves;
            for (int i = 407; i <= 434; i++)
                materials[i] = Material.CherryLeaves;
            for (int i = 435; i <= 462; i++)
                materials[i] = Material.DarkOakLeaves;
            for (int i = 463; i <= 490; i++)
                materials[i] = Material.PaleOakLeaves;
            for (int i = 491; i <= 518; i++)
                materials[i] = Material.MangroveLeaves;
            for (int i = 519; i <= 546; i++)
                materials[i] = Material.RedPoplarLeaves;
            for (int i = 547; i <= 574; i++)
                materials[i] = Material.OrangePoplarLeaves;
            for (int i = 575; i <= 602; i++)
                materials[i] = Material.YellowPoplarLeaves;
            for (int i = 603; i <= 630; i++)
                materials[i] = Material.AzaleaLeaves;
            for (int i = 631; i <= 658; i++)
                materials[i] = Material.FloweringAzaleaLeaves;
            materials[659] = Material.Sponge;
            materials[660] = Material.WetSponge;
            materials[661] = Material.Glass;
            materials[662] = Material.LapisOre;
            materials[663] = Material.DeepslateLapisOre;
            materials[664] = Material.LapisBlock;
            for (int i = 665; i <= 676; i++)
                materials[i] = Material.Dispenser;
            materials[677] = Material.Sandstone;
            materials[678] = Material.ChiseledSandstone;
            materials[679] = Material.CutSandstone;
            for (int i = 680; i <= 2029; i++)
                materials[i] = Material.NoteBlock;
            for (int i = 2030; i <= 2045; i++)
                materials[i] = Material.WhiteBed;
            for (int i = 2046; i <= 2061; i++)
                materials[i] = Material.OrangeBed;
            for (int i = 2062; i <= 2077; i++)
                materials[i] = Material.MagentaBed;
            for (int i = 2078; i <= 2093; i++)
                materials[i] = Material.LightBlueBed;
            for (int i = 2094; i <= 2109; i++)
                materials[i] = Material.YellowBed;
            for (int i = 2110; i <= 2125; i++)
                materials[i] = Material.LimeBed;
            for (int i = 2126; i <= 2141; i++)
                materials[i] = Material.PinkBed;
            for (int i = 2142; i <= 2157; i++)
                materials[i] = Material.GrayBed;
            for (int i = 2158; i <= 2173; i++)
                materials[i] = Material.LightGrayBed;
            for (int i = 2174; i <= 2189; i++)
                materials[i] = Material.CyanBed;
            for (int i = 2190; i <= 2205; i++)
                materials[i] = Material.PurpleBed;
            for (int i = 2206; i <= 2221; i++)
                materials[i] = Material.BlueBed;
            for (int i = 2222; i <= 2237; i++)
                materials[i] = Material.BrownBed;
            for (int i = 2238; i <= 2253; i++)
                materials[i] = Material.GreenBed;
            for (int i = 2254; i <= 2269; i++)
                materials[i] = Material.RedBed;
            for (int i = 2270; i <= 2285; i++)
                materials[i] = Material.BlackBed;
            for (int i = 2286; i <= 2301; i++)
                materials[i] = Material.StrawBed;
            for (int i = 2302; i <= 2325; i++)
                materials[i] = Material.PoweredRail;
            for (int i = 2326; i <= 2349; i++)
                materials[i] = Material.DetectorRail;
            for (int i = 2350; i <= 2361; i++)
                materials[i] = Material.StickyPiston;
            materials[2362] = Material.Cobweb;
            materials[2363] = Material.ShortGrass;
            materials[2364] = Material.Fern;
            materials[2365] = Material.DeadBush;
            materials[2366] = Material.Bush;
            materials[2367] = Material.RedShrub;
            materials[2368] = Material.ShortDryGrass;
            materials[2369] = Material.TallDryGrass;
            materials[2370] = Material.Seagrass;
            for (int i = 2371; i <= 2372; i++)
                materials[i] = Material.TallSeagrass;
            for (int i = 2373; i <= 2384; i++)
                materials[i] = Material.Piston;
            for (int i = 2385; i <= 2408; i++)
                materials[i] = Material.PistonHead;
            materials[2409] = Material.WhiteWool;
            materials[2410] = Material.OrangeWool;
            materials[2411] = Material.MagentaWool;
            materials[2412] = Material.LightBlueWool;
            materials[2413] = Material.YellowWool;
            materials[2414] = Material.LimeWool;
            materials[2415] = Material.PinkWool;
            materials[2416] = Material.GrayWool;
            materials[2417] = Material.LightGrayWool;
            materials[2418] = Material.CyanWool;
            materials[2419] = Material.PurpleWool;
            materials[2420] = Material.BlueWool;
            materials[2421] = Material.BrownWool;
            materials[2422] = Material.GreenWool;
            materials[2423] = Material.RedWool;
            materials[2424] = Material.BlackWool;
            for (int i = 2425; i <= 2504; i++)
                materials[i] = Material.WhiteWoolStairs;
            for (int i = 2505; i <= 2584; i++)
                materials[i] = Material.OrangeWoolStairs;
            for (int i = 2585; i <= 2664; i++)
                materials[i] = Material.MagentaWoolStairs;
            for (int i = 2665; i <= 2744; i++)
                materials[i] = Material.LightBlueWoolStairs;
            for (int i = 2745; i <= 2824; i++)
                materials[i] = Material.YellowWoolStairs;
            for (int i = 2825; i <= 2904; i++)
                materials[i] = Material.LimeWoolStairs;
            for (int i = 2905; i <= 2984; i++)
                materials[i] = Material.PinkWoolStairs;
            for (int i = 2985; i <= 3064; i++)
                materials[i] = Material.GrayWoolStairs;
            for (int i = 3065; i <= 3144; i++)
                materials[i] = Material.LightGrayWoolStairs;
            for (int i = 3145; i <= 3224; i++)
                materials[i] = Material.CyanWoolStairs;
            for (int i = 3225; i <= 3304; i++)
                materials[i] = Material.PurpleWoolStairs;
            for (int i = 3305; i <= 3384; i++)
                materials[i] = Material.BlueWoolStairs;
            for (int i = 3385; i <= 3464; i++)
                materials[i] = Material.BrownWoolStairs;
            for (int i = 3465; i <= 3544; i++)
                materials[i] = Material.GreenWoolStairs;
            for (int i = 3545; i <= 3624; i++)
                materials[i] = Material.RedWoolStairs;
            for (int i = 3625; i <= 3704; i++)
                materials[i] = Material.BlackWoolStairs;
            for (int i = 3705; i <= 3710; i++)
                materials[i] = Material.WhiteWoolSlab;
            for (int i = 3711; i <= 3716; i++)
                materials[i] = Material.OrangeWoolSlab;
            for (int i = 3717; i <= 3722; i++)
                materials[i] = Material.MagentaWoolSlab;
            for (int i = 3723; i <= 3728; i++)
                materials[i] = Material.LightBlueWoolSlab;
            for (int i = 3729; i <= 3734; i++)
                materials[i] = Material.YellowWoolSlab;
            for (int i = 3735; i <= 3740; i++)
                materials[i] = Material.LimeWoolSlab;
            for (int i = 3741; i <= 3746; i++)
                materials[i] = Material.PinkWoolSlab;
            for (int i = 3747; i <= 3752; i++)
                materials[i] = Material.GrayWoolSlab;
            for (int i = 3753; i <= 3758; i++)
                materials[i] = Material.LightGrayWoolSlab;
            for (int i = 3759; i <= 3764; i++)
                materials[i] = Material.CyanWoolSlab;
            for (int i = 3765; i <= 3770; i++)
                materials[i] = Material.PurpleWoolSlab;
            for (int i = 3771; i <= 3776; i++)
                materials[i] = Material.BlueWoolSlab;
            for (int i = 3777; i <= 3782; i++)
                materials[i] = Material.BrownWoolSlab;
            for (int i = 3783; i <= 3788; i++)
                materials[i] = Material.GreenWoolSlab;
            for (int i = 3789; i <= 3794; i++)
                materials[i] = Material.RedWoolSlab;
            for (int i = 3795; i <= 3800; i++)
                materials[i] = Material.BlackWoolSlab;
            for (int i = 3801; i <= 3812; i++)
                materials[i] = Material.MovingPiston;
            materials[3813] = Material.Dandelion;
            materials[3814] = Material.GoldenDandelion;
            materials[3815] = Material.Torchflower;
            materials[3816] = Material.Poppy;
            materials[3817] = Material.BlueOrchid;
            materials[3818] = Material.Allium;
            materials[3819] = Material.AzureBluet;
            materials[3820] = Material.RedTulip;
            materials[3821] = Material.OrangeTulip;
            materials[3822] = Material.WhiteTulip;
            materials[3823] = Material.PinkTulip;
            materials[3824] = Material.OxeyeDaisy;
            materials[3825] = Material.Cornflower;
            materials[3826] = Material.WitherRose;
            materials[3827] = Material.LilyOfTheValley;
            materials[3828] = Material.BrownMushroom;
            materials[3829] = Material.RedMushroom;
            materials[3830] = Material.GoldBlock;
            materials[3831] = Material.IronBlock;
            materials[3832] = Material.Bricks;
            for (int i = 3833; i <= 3834; i++)
                materials[i] = Material.Tnt;
            materials[3835] = Material.Bookshelf;
            for (int i = 3836; i <= 4091; i++)
                materials[i] = Material.ChiseledBookshelf;
            for (int i = 4092; i <= 4155; i++)
                materials[i] = Material.AcaciaShelf;
            for (int i = 4156; i <= 4219; i++)
                materials[i] = Material.BambooShelf;
            for (int i = 4220; i <= 4283; i++)
                materials[i] = Material.BirchShelf;
            for (int i = 4284; i <= 4347; i++)
                materials[i] = Material.CherryShelf;
            for (int i = 4348; i <= 4411; i++)
                materials[i] = Material.CrimsonShelf;
            for (int i = 4412; i <= 4475; i++)
                materials[i] = Material.DarkOakShelf;
            for (int i = 4476; i <= 4539; i++)
                materials[i] = Material.JungleShelf;
            for (int i = 4540; i <= 4603; i++)
                materials[i] = Material.MangroveShelf;
            for (int i = 4604; i <= 4667; i++)
                materials[i] = Material.OakShelf;
            for (int i = 4668; i <= 4731; i++)
                materials[i] = Material.PaleOakShelf;
            for (int i = 4732; i <= 4795; i++)
                materials[i] = Material.PoplarShelf;
            for (int i = 4796; i <= 4859; i++)
                materials[i] = Material.SpruceShelf;
            for (int i = 4860; i <= 4923; i++)
                materials[i] = Material.WarpedShelf;
            materials[4924] = Material.MossyCobblestone;
            materials[4925] = Material.Obsidian;
            materials[4926] = Material.Torch;
            for (int i = 4927; i <= 4930; i++)
                materials[i] = Material.WallTorch;
            for (int i = 4931; i <= 5442; i++)
                materials[i] = Material.Fire;
            materials[5443] = Material.SoulFire;
            materials[5444] = Material.Spawner;
            for (int i = 5445; i <= 5462; i++)
                materials[i] = Material.CreakingHeart;
            for (int i = 5463; i <= 5542; i++)
                materials[i] = Material.OakStairs;
            for (int i = 5543; i <= 5566; i++)
                materials[i] = Material.Chest;
            for (int i = 5567; i <= 6862; i++)
                materials[i] = Material.RedstoneWire;
            materials[6863] = Material.DiamondOre;
            materials[6864] = Material.DeepslateDiamondOre;
            materials[6865] = Material.DiamondBlock;
            materials[6866] = Material.CraftingTable;
            for (int i = 6867; i <= 6874; i++)
                materials[i] = Material.Wheat;
            for (int i = 6875; i <= 6882; i++)
                materials[i] = Material.Farmland;
            for (int i = 6883; i <= 6890; i++)
                materials[i] = Material.Furnace;
            for (int i = 6891; i <= 6922; i++)
                materials[i] = Material.OakSign;
            for (int i = 6923; i <= 6954; i++)
                materials[i] = Material.SpruceSign;
            for (int i = 6955; i <= 6986; i++)
                materials[i] = Material.BirchSign;
            for (int i = 6987; i <= 7018; i++)
                materials[i] = Material.AcaciaSign;
            for (int i = 7019; i <= 7050; i++)
                materials[i] = Material.CherrySign;
            for (int i = 7051; i <= 7082; i++)
                materials[i] = Material.JungleSign;
            for (int i = 7083; i <= 7114; i++)
                materials[i] = Material.DarkOakSign;
            for (int i = 7115; i <= 7146; i++)
                materials[i] = Material.PaleOakSign;
            for (int i = 7147; i <= 7178; i++)
                materials[i] = Material.MangroveSign;
            for (int i = 7179; i <= 7210; i++)
                materials[i] = Material.PoplarSign;
            for (int i = 7211; i <= 7242; i++)
                materials[i] = Material.BambooSign;
            for (int i = 7243; i <= 7306; i++)
                materials[i] = Material.OakDoor;
            for (int i = 7307; i <= 7314; i++)
                materials[i] = Material.Ladder;
            for (int i = 7315; i <= 7334; i++)
                materials[i] = Material.Rail;
            for (int i = 7335; i <= 7414; i++)
                materials[i] = Material.CobblestoneStairs;
            for (int i = 7415; i <= 7422; i++)
                materials[i] = Material.OakWallSign;
            for (int i = 7423; i <= 7430; i++)
                materials[i] = Material.SpruceWallSign;
            for (int i = 7431; i <= 7438; i++)
                materials[i] = Material.BirchWallSign;
            for (int i = 7439; i <= 7446; i++)
                materials[i] = Material.AcaciaWallSign;
            for (int i = 7447; i <= 7454; i++)
                materials[i] = Material.CherryWallSign;
            for (int i = 7455; i <= 7462; i++)
                materials[i] = Material.JungleWallSign;
            for (int i = 7463; i <= 7470; i++)
                materials[i] = Material.DarkOakWallSign;
            for (int i = 7471; i <= 7478; i++)
                materials[i] = Material.PaleOakWallSign;
            for (int i = 7479; i <= 7486; i++)
                materials[i] = Material.MangroveWallSign;
            for (int i = 7487; i <= 7494; i++)
                materials[i] = Material.PoplarWallSign;
            for (int i = 7495; i <= 7502; i++)
                materials[i] = Material.BambooWallSign;
            for (int i = 7503; i <= 7566; i++)
                materials[i] = Material.OakHangingSign;
            for (int i = 7567; i <= 7630; i++)
                materials[i] = Material.SpruceHangingSign;
            for (int i = 7631; i <= 7694; i++)
                materials[i] = Material.BirchHangingSign;
            for (int i = 7695; i <= 7758; i++)
                materials[i] = Material.AcaciaHangingSign;
            for (int i = 7759; i <= 7822; i++)
                materials[i] = Material.CherryHangingSign;
            for (int i = 7823; i <= 7886; i++)
                materials[i] = Material.JungleHangingSign;
            for (int i = 7887; i <= 7950; i++)
                materials[i] = Material.DarkOakHangingSign;
            for (int i = 7951; i <= 8014; i++)
                materials[i] = Material.PaleOakHangingSign;
            for (int i = 8015; i <= 8078; i++)
                materials[i] = Material.CrimsonHangingSign;
            for (int i = 8079; i <= 8142; i++)
                materials[i] = Material.WarpedHangingSign;
            for (int i = 8143; i <= 8206; i++)
                materials[i] = Material.MangroveHangingSign;
            for (int i = 8207; i <= 8270; i++)
                materials[i] = Material.PoplarHangingSign;
            for (int i = 8271; i <= 8334; i++)
                materials[i] = Material.BambooHangingSign;
            for (int i = 8335; i <= 8342; i++)
                materials[i] = Material.OakWallHangingSign;
            for (int i = 8343; i <= 8350; i++)
                materials[i] = Material.SpruceWallHangingSign;
            for (int i = 8351; i <= 8358; i++)
                materials[i] = Material.BirchWallHangingSign;
            for (int i = 8359; i <= 8366; i++)
                materials[i] = Material.AcaciaWallHangingSign;
            for (int i = 8367; i <= 8374; i++)
                materials[i] = Material.CherryWallHangingSign;
            for (int i = 8375; i <= 8382; i++)
                materials[i] = Material.JungleWallHangingSign;
            for (int i = 8383; i <= 8390; i++)
                materials[i] = Material.DarkOakWallHangingSign;
            for (int i = 8391; i <= 8398; i++)
                materials[i] = Material.PaleOakWallHangingSign;
            for (int i = 8399; i <= 8406; i++)
                materials[i] = Material.MangroveWallHangingSign;
            for (int i = 8407; i <= 8414; i++)
                materials[i] = Material.PoplarWallHangingSign;
            for (int i = 8415; i <= 8422; i++)
                materials[i] = Material.CrimsonWallHangingSign;
            for (int i = 8423; i <= 8430; i++)
                materials[i] = Material.WarpedWallHangingSign;
            for (int i = 8431; i <= 8438; i++)
                materials[i] = Material.BambooWallHangingSign;
            for (int i = 8439; i <= 8462; i++)
                materials[i] = Material.Lever;
            for (int i = 8463; i <= 8464; i++)
                materials[i] = Material.StonePressurePlate;
            for (int i = 8465; i <= 8528; i++)
                materials[i] = Material.IronDoor;
            for (int i = 8529; i <= 8530; i++)
                materials[i] = Material.OakPressurePlate;
            for (int i = 8531; i <= 8532; i++)
                materials[i] = Material.SprucePressurePlate;
            for (int i = 8533; i <= 8534; i++)
                materials[i] = Material.BirchPressurePlate;
            for (int i = 8535; i <= 8536; i++)
                materials[i] = Material.JunglePressurePlate;
            for (int i = 8537; i <= 8538; i++)
                materials[i] = Material.AcaciaPressurePlate;
            for (int i = 8539; i <= 8540; i++)
                materials[i] = Material.CherryPressurePlate;
            for (int i = 8541; i <= 8542; i++)
                materials[i] = Material.DarkOakPressurePlate;
            for (int i = 8543; i <= 8544; i++)
                materials[i] = Material.PaleOakPressurePlate;
            for (int i = 8545; i <= 8546; i++)
                materials[i] = Material.MangrovePressurePlate;
            for (int i = 8547; i <= 8548; i++)
                materials[i] = Material.PoplarPressurePlate;
            for (int i = 8549; i <= 8550; i++)
                materials[i] = Material.BambooPressurePlate;
            for (int i = 8551; i <= 8552; i++)
                materials[i] = Material.RedstoneOre;
            for (int i = 8553; i <= 8554; i++)
                materials[i] = Material.DeepslateRedstoneOre;
            for (int i = 8555; i <= 8556; i++)
                materials[i] = Material.RedstoneTorch;
            for (int i = 8557; i <= 8564; i++)
                materials[i] = Material.RedstoneWallTorch;
            for (int i = 8565; i <= 8588; i++)
                materials[i] = Material.StoneButton;
            for (int i = 8589; i <= 8596; i++)
                materials[i] = Material.Snow;
            materials[8597] = Material.Ice;
            materials[8598] = Material.SnowBlock;
            for (int i = 8599; i <= 8614; i++)
                materials[i] = Material.Cactus;
            materials[8615] = Material.CactusFlower;
            materials[8616] = Material.Clay;
            for (int i = 8617; i <= 8632; i++)
                materials[i] = Material.SugarCane;
            for (int i = 8633; i <= 8634; i++)
                materials[i] = Material.Jukebox;
            for (int i = 8635; i <= 8666; i++)
                materials[i] = Material.OakFence;
            materials[8667] = Material.Netherrack;
            materials[8668] = Material.SoulSand;
            materials[8669] = Material.SoulSoil;
            for (int i = 8670; i <= 8672; i++)
                materials[i] = Material.Basalt;
            for (int i = 8673; i <= 8675; i++)
                materials[i] = Material.PolishedBasalt;
            materials[8676] = Material.SoulTorch;
            for (int i = 8677; i <= 8680; i++)
                materials[i] = Material.SoulWallTorch;
            materials[8681] = Material.CopperTorch;
            for (int i = 8682; i <= 8685; i++)
                materials[i] = Material.CopperWallTorch;
            materials[8686] = Material.Glowstone;
            for (int i = 8687; i <= 8688; i++)
                materials[i] = Material.NetherPortal;
            for (int i = 8689; i <= 8692; i++)
                materials[i] = Material.CarvedPumpkin;
            for (int i = 8693; i <= 8696; i++)
                materials[i] = Material.JackOLantern;
            for (int i = 8697; i <= 8703; i++)
                materials[i] = Material.Cake;
            for (int i = 8704; i <= 8767; i++)
                materials[i] = Material.Repeater;
            materials[8768] = Material.WhiteStainedGlass;
            materials[8769] = Material.OrangeStainedGlass;
            materials[8770] = Material.MagentaStainedGlass;
            materials[8771] = Material.LightBlueStainedGlass;
            materials[8772] = Material.YellowStainedGlass;
            materials[8773] = Material.LimeStainedGlass;
            materials[8774] = Material.PinkStainedGlass;
            materials[8775] = Material.GrayStainedGlass;
            materials[8776] = Material.LightGrayStainedGlass;
            materials[8777] = Material.CyanStainedGlass;
            materials[8778] = Material.PurpleStainedGlass;
            materials[8779] = Material.BlueStainedGlass;
            materials[8780] = Material.BrownStainedGlass;
            materials[8781] = Material.GreenStainedGlass;
            materials[8782] = Material.RedStainedGlass;
            materials[8783] = Material.BlackStainedGlass;
            for (int i = 8784; i <= 8847; i++)
                materials[i] = Material.OakTrapdoor;
            for (int i = 8848; i <= 8911; i++)
                materials[i] = Material.SpruceTrapdoor;
            for (int i = 8912; i <= 8975; i++)
                materials[i] = Material.BirchTrapdoor;
            for (int i = 8976; i <= 9039; i++)
                materials[i] = Material.JungleTrapdoor;
            for (int i = 9040; i <= 9103; i++)
                materials[i] = Material.AcaciaTrapdoor;
            for (int i = 9104; i <= 9167; i++)
                materials[i] = Material.CherryTrapdoor;
            for (int i = 9168; i <= 9231; i++)
                materials[i] = Material.DarkOakTrapdoor;
            for (int i = 9232; i <= 9295; i++)
                materials[i] = Material.PaleOakTrapdoor;
            for (int i = 9296; i <= 9359; i++)
                materials[i] = Material.MangroveTrapdoor;
            for (int i = 9360; i <= 9423; i++)
                materials[i] = Material.PoplarTrapdoor;
            for (int i = 9424; i <= 9487; i++)
                materials[i] = Material.BambooTrapdoor;
            materials[9488] = Material.StoneBricks;
            materials[9489] = Material.MossyStoneBricks;
            materials[9490] = Material.CrackedStoneBricks;
            materials[9491] = Material.ChiseledStoneBricks;
            materials[9492] = Material.PackedMud;
            materials[9493] = Material.MudBricks;
            materials[9494] = Material.InfestedStone;
            materials[9495] = Material.InfestedCobblestone;
            materials[9496] = Material.InfestedStoneBricks;
            materials[9497] = Material.InfestedMossyStoneBricks;
            materials[9498] = Material.InfestedCrackedStoneBricks;
            materials[9499] = Material.InfestedChiseledStoneBricks;
            for (int i = 9500; i <= 9563; i++)
                materials[i] = Material.BrownMushroomBlock;
            for (int i = 9564; i <= 9627; i++)
                materials[i] = Material.RedMushroomBlock;
            for (int i = 9628; i <= 9691; i++)
                materials[i] = Material.MushroomStem;
            for (int i = 9692; i <= 9723; i++)
                materials[i] = Material.IronBars;
            for (int i = 9724; i <= 9755; i++)
                materials[i] = Material.CopperBars;
            for (int i = 9756; i <= 9787; i++)
                materials[i] = Material.ExposedCopperBars;
            for (int i = 9788; i <= 9819; i++)
                materials[i] = Material.WeatheredCopperBars;
            for (int i = 9820; i <= 9851; i++)
                materials[i] = Material.OxidizedCopperBars;
            for (int i = 9852; i <= 9883; i++)
                materials[i] = Material.WaxedCopperBars;
            for (int i = 9884; i <= 9915; i++)
                materials[i] = Material.WaxedExposedCopperBars;
            for (int i = 9916; i <= 9947; i++)
                materials[i] = Material.WaxedWeatheredCopperBars;
            for (int i = 9948; i <= 9979; i++)
                materials[i] = Material.WaxedOxidizedCopperBars;
            for (int i = 9980; i <= 9985; i++)
                materials[i] = Material.IronChain;
            for (int i = 9986; i <= 9991; i++)
                materials[i] = Material.CopperChain;
            for (int i = 9992; i <= 9997; i++)
                materials[i] = Material.ExposedCopperChain;
            for (int i = 9998; i <= 10003; i++)
                materials[i] = Material.WeatheredCopperChain;
            for (int i = 10004; i <= 10009; i++)
                materials[i] = Material.OxidizedCopperChain;
            for (int i = 10010; i <= 10015; i++)
                materials[i] = Material.WaxedCopperChain;
            for (int i = 10016; i <= 10021; i++)
                materials[i] = Material.WaxedExposedCopperChain;
            for (int i = 10022; i <= 10027; i++)
                materials[i] = Material.WaxedWeatheredCopperChain;
            for (int i = 10028; i <= 10033; i++)
                materials[i] = Material.WaxedOxidizedCopperChain;
            for (int i = 10034; i <= 10065; i++)
                materials[i] = Material.GlassPane;
            materials[10066] = Material.Pumpkin;
            materials[10067] = Material.Melon;
            for (int i = 10068; i <= 10071; i++)
                materials[i] = Material.AttachedPumpkinStem;
            for (int i = 10072; i <= 10075; i++)
                materials[i] = Material.AttachedMelonStem;
            for (int i = 10076; i <= 10083; i++)
                materials[i] = Material.PumpkinStem;
            for (int i = 10084; i <= 10091; i++)
                materials[i] = Material.MelonStem;
            for (int i = 10092; i <= 10123; i++)
                materials[i] = Material.Vine;
            for (int i = 10124; i <= 10251; i++)
                materials[i] = Material.GlowLichen;
            for (int i = 10252; i <= 10379; i++)
                materials[i] = Material.ResinClump;
            for (int i = 10380; i <= 10411; i++)
                materials[i] = Material.OakFenceGate;
            for (int i = 10412; i <= 10491; i++)
                materials[i] = Material.BrickStairs;
            for (int i = 10492; i <= 10571; i++)
                materials[i] = Material.StoneBrickStairs;
            for (int i = 10572; i <= 10651; i++)
                materials[i] = Material.MudBrickStairs;
            for (int i = 10652; i <= 10653; i++)
                materials[i] = Material.Mycelium;
            materials[10654] = Material.LilyPad;
            materials[10655] = Material.ResinBlock;
            materials[10656] = Material.ResinBricks;
            for (int i = 10657; i <= 10736; i++)
                materials[i] = Material.ResinBrickStairs;
            for (int i = 10737; i <= 10742; i++)
                materials[i] = Material.ResinBrickSlab;
            for (int i = 10743; i <= 11066; i++)
                materials[i] = Material.ResinBrickWall;
            materials[11067] = Material.ChiseledResinBricks;
            materials[11068] = Material.NetherBricks;
            for (int i = 11069; i <= 11100; i++)
                materials[i] = Material.NetherBrickFence;
            for (int i = 11101; i <= 11180; i++)
                materials[i] = Material.NetherBrickStairs;
            for (int i = 11181; i <= 11184; i++)
                materials[i] = Material.NetherWart;
            materials[11185] = Material.EnchantingTable;
            for (int i = 11186; i <= 11193; i++)
                materials[i] = Material.BrewingStand;
            materials[11194] = Material.Cauldron;
            for (int i = 11195; i <= 11197; i++)
                materials[i] = Material.WaterCauldron;
            materials[11198] = Material.LavaCauldron;
            for (int i = 11199; i <= 11201; i++)
                materials[i] = Material.PowderSnowCauldron;
            materials[11202] = Material.EndPortal;
            for (int i = 11203; i <= 11210; i++)
                materials[i] = Material.EndPortalFrame;
            materials[11211] = Material.EndStone;
            materials[11212] = Material.DragonEgg;
            for (int i = 11213; i <= 11214; i++)
                materials[i] = Material.RedstoneLamp;
            for (int i = 11215; i <= 11226; i++)
                materials[i] = Material.Cocoa;
            for (int i = 11227; i <= 11234; i++)
                materials[i] = Material.ShelfMushroom;
            for (int i = 11235; i <= 11314; i++)
                materials[i] = Material.SandstoneStairs;
            materials[11315] = Material.EmeraldOre;
            materials[11316] = Material.DeepslateEmeraldOre;
            for (int i = 11317; i <= 11324; i++)
                materials[i] = Material.EnderChest;
            for (int i = 11325; i <= 11340; i++)
                materials[i] = Material.TripwireHook;
            for (int i = 11341; i <= 11468; i++)
                materials[i] = Material.Tripwire;
            materials[11469] = Material.EmeraldBlock;
            for (int i = 11470; i <= 11549; i++)
                materials[i] = Material.SpruceStairs;
            for (int i = 11550; i <= 11629; i++)
                materials[i] = Material.BirchStairs;
            for (int i = 11630; i <= 11709; i++)
                materials[i] = Material.JungleStairs;
            for (int i = 11710; i <= 11721; i++)
                materials[i] = Material.CommandBlock;
            materials[11722] = Material.Beacon;
            for (int i = 11723; i <= 12046; i++)
                materials[i] = Material.CobblestoneWall;
            for (int i = 12047; i <= 12370; i++)
                materials[i] = Material.MossyCobblestoneWall;
            materials[12371] = Material.FlowerPot;
            materials[12372] = Material.PottedTorchflower;
            materials[12373] = Material.PottedOakSapling;
            materials[12374] = Material.PottedSpruceSapling;
            materials[12375] = Material.PottedBirchSapling;
            materials[12376] = Material.PottedJungleSapling;
            materials[12377] = Material.PottedAcaciaSapling;
            materials[12378] = Material.PottedCherrySapling;
            materials[12379] = Material.PottedDarkOakSapling;
            materials[12380] = Material.PottedPaleOakSapling;
            materials[12381] = Material.PottedPoplarSapling;
            materials[12382] = Material.PottedMangrovePropagule;
            materials[12383] = Material.PottedFern;
            materials[12384] = Material.PottedDandelion;
            materials[12385] = Material.PottedGoldenDandelion;
            materials[12386] = Material.PottedPoppy;
            materials[12387] = Material.PottedBlueOrchid;
            materials[12388] = Material.PottedAllium;
            materials[12389] = Material.PottedAzureBluet;
            materials[12390] = Material.PottedRedTulip;
            materials[12391] = Material.PottedOrangeTulip;
            materials[12392] = Material.PottedWhiteTulip;
            materials[12393] = Material.PottedPinkTulip;
            materials[12394] = Material.PottedOxeyeDaisy;
            materials[12395] = Material.PottedCornflower;
            materials[12396] = Material.PottedLilyOfTheValley;
            materials[12397] = Material.PottedWitherRose;
            materials[12398] = Material.PottedRedMushroom;
            materials[12399] = Material.PottedBrownMushroom;
            materials[12400] = Material.PottedDeadBush;
            materials[12401] = Material.PottedCactus;
            for (int i = 12402; i <= 12409; i++)
                materials[i] = Material.Carrots;
            for (int i = 12410; i <= 12417; i++)
                materials[i] = Material.Potatoes;
            for (int i = 12418; i <= 12441; i++)
                materials[i] = Material.OakButton;
            for (int i = 12442; i <= 12465; i++)
                materials[i] = Material.SpruceButton;
            for (int i = 12466; i <= 12489; i++)
                materials[i] = Material.BirchButton;
            for (int i = 12490; i <= 12513; i++)
                materials[i] = Material.JungleButton;
            for (int i = 12514; i <= 12537; i++)
                materials[i] = Material.AcaciaButton;
            for (int i = 12538; i <= 12561; i++)
                materials[i] = Material.CherryButton;
            for (int i = 12562; i <= 12585; i++)
                materials[i] = Material.DarkOakButton;
            for (int i = 12586; i <= 12609; i++)
                materials[i] = Material.PaleOakButton;
            for (int i = 12610; i <= 12633; i++)
                materials[i] = Material.MangroveButton;
            for (int i = 12634; i <= 12657; i++)
                materials[i] = Material.PoplarButton;
            for (int i = 12658; i <= 12681; i++)
                materials[i] = Material.BambooButton;
            for (int i = 12682; i <= 12713; i++)
                materials[i] = Material.SkeletonSkull;
            for (int i = 12714; i <= 12721; i++)
                materials[i] = Material.SkeletonWallSkull;
            for (int i = 12722; i <= 12753; i++)
                materials[i] = Material.WitherSkeletonSkull;
            for (int i = 12754; i <= 12761; i++)
                materials[i] = Material.WitherSkeletonWallSkull;
            for (int i = 12762; i <= 12793; i++)
                materials[i] = Material.ZombieHead;
            for (int i = 12794; i <= 12801; i++)
                materials[i] = Material.ZombieWallHead;
            for (int i = 12802; i <= 12833; i++)
                materials[i] = Material.PlayerHead;
            for (int i = 12834; i <= 12841; i++)
                materials[i] = Material.PlayerWallHead;
            for (int i = 12842; i <= 12873; i++)
                materials[i] = Material.CreeperHead;
            for (int i = 12874; i <= 12881; i++)
                materials[i] = Material.CreeperWallHead;
            for (int i = 12882; i <= 12913; i++)
                materials[i] = Material.DragonHead;
            for (int i = 12914; i <= 12921; i++)
                materials[i] = Material.DragonWallHead;
            for (int i = 12922; i <= 12953; i++)
                materials[i] = Material.PiglinHead;
            for (int i = 12954; i <= 12961; i++)
                materials[i] = Material.PiglinWallHead;
            for (int i = 12962; i <= 12965; i++)
                materials[i] = Material.Anvil;
            for (int i = 12966; i <= 12969; i++)
                materials[i] = Material.ChippedAnvil;
            for (int i = 12970; i <= 12973; i++)
                materials[i] = Material.DamagedAnvil;
            for (int i = 12974; i <= 12997; i++)
                materials[i] = Material.TrappedChest;
            for (int i = 12998; i <= 13013; i++)
                materials[i] = Material.LightWeightedPressurePlate;
            for (int i = 13014; i <= 13029; i++)
                materials[i] = Material.HeavyWeightedPressurePlate;
            for (int i = 13030; i <= 13045; i++)
                materials[i] = Material.Comparator;
            for (int i = 13046; i <= 13077; i++)
                materials[i] = Material.DaylightDetector;
            materials[13078] = Material.RedstoneBlock;
            materials[13079] = Material.NetherQuartzOre;
            for (int i = 13080; i <= 13089; i++)
                materials[i] = Material.Hopper;
            materials[13090] = Material.QuartzBlock;
            materials[13091] = Material.ChiseledQuartzBlock;
            for (int i = 13092; i <= 13094; i++)
                materials[i] = Material.QuartzPillar;
            for (int i = 13095; i <= 13174; i++)
                materials[i] = Material.QuartzStairs;
            for (int i = 13175; i <= 13198; i++)
                materials[i] = Material.ActivatorRail;
            for (int i = 13199; i <= 13210; i++)
                materials[i] = Material.Dropper;
            materials[13211] = Material.WhiteTerracotta;
            materials[13212] = Material.OrangeTerracotta;
            materials[13213] = Material.MagentaTerracotta;
            materials[13214] = Material.LightBlueTerracotta;
            materials[13215] = Material.YellowTerracotta;
            materials[13216] = Material.LimeTerracotta;
            materials[13217] = Material.PinkTerracotta;
            materials[13218] = Material.GrayTerracotta;
            materials[13219] = Material.LightGrayTerracotta;
            materials[13220] = Material.CyanTerracotta;
            materials[13221] = Material.PurpleTerracotta;
            materials[13222] = Material.BlueTerracotta;
            materials[13223] = Material.BrownTerracotta;
            materials[13224] = Material.GreenTerracotta;
            materials[13225] = Material.RedTerracotta;
            materials[13226] = Material.BlackTerracotta;
            for (int i = 13227; i <= 13258; i++)
                materials[i] = Material.WhiteStainedGlassPane;
            for (int i = 13259; i <= 13290; i++)
                materials[i] = Material.OrangeStainedGlassPane;
            for (int i = 13291; i <= 13322; i++)
                materials[i] = Material.MagentaStainedGlassPane;
            for (int i = 13323; i <= 13354; i++)
                materials[i] = Material.LightBlueStainedGlassPane;
            for (int i = 13355; i <= 13386; i++)
                materials[i] = Material.YellowStainedGlassPane;
            for (int i = 13387; i <= 13418; i++)
                materials[i] = Material.LimeStainedGlassPane;
            for (int i = 13419; i <= 13450; i++)
                materials[i] = Material.PinkStainedGlassPane;
            for (int i = 13451; i <= 13482; i++)
                materials[i] = Material.GrayStainedGlassPane;
            for (int i = 13483; i <= 13514; i++)
                materials[i] = Material.LightGrayStainedGlassPane;
            for (int i = 13515; i <= 13546; i++)
                materials[i] = Material.CyanStainedGlassPane;
            for (int i = 13547; i <= 13578; i++)
                materials[i] = Material.PurpleStainedGlassPane;
            for (int i = 13579; i <= 13610; i++)
                materials[i] = Material.BlueStainedGlassPane;
            for (int i = 13611; i <= 13642; i++)
                materials[i] = Material.BrownStainedGlassPane;
            for (int i = 13643; i <= 13674; i++)
                materials[i] = Material.GreenStainedGlassPane;
            for (int i = 13675; i <= 13706; i++)
                materials[i] = Material.RedStainedGlassPane;
            for (int i = 13707; i <= 13738; i++)
                materials[i] = Material.BlackStainedGlassPane;
            for (int i = 13739; i <= 13818; i++)
                materials[i] = Material.AcaciaStairs;
            for (int i = 13819; i <= 13898; i++)
                materials[i] = Material.CherryStairs;
            for (int i = 13899; i <= 13978; i++)
                materials[i] = Material.DarkOakStairs;
            for (int i = 13979; i <= 14058; i++)
                materials[i] = Material.PaleOakStairs;
            for (int i = 14059; i <= 14138; i++)
                materials[i] = Material.MangroveStairs;
            for (int i = 14139; i <= 14218; i++)
                materials[i] = Material.PoplarStairs;
            for (int i = 14219; i <= 14298; i++)
                materials[i] = Material.BambooStairs;
            for (int i = 14299; i <= 14378; i++)
                materials[i] = Material.BambooMosaicStairs;
            materials[14379] = Material.SlimeBlock;
            for (int i = 14380; i <= 14381; i++)
                materials[i] = Material.Barrier;
            for (int i = 14382; i <= 14413; i++)
                materials[i] = Material.Light;
            for (int i = 14414; i <= 14477; i++)
                materials[i] = Material.IronTrapdoor;
            materials[14478] = Material.Prismarine;
            materials[14479] = Material.PrismarineBricks;
            materials[14480] = Material.DarkPrismarine;
            for (int i = 14481; i <= 14560; i++)
                materials[i] = Material.PrismarineStairs;
            for (int i = 14561; i <= 14640; i++)
                materials[i] = Material.PrismarineBrickStairs;
            for (int i = 14641; i <= 14720; i++)
                materials[i] = Material.DarkPrismarineStairs;
            for (int i = 14721; i <= 14726; i++)
                materials[i] = Material.PrismarineSlab;
            for (int i = 14727; i <= 14732; i++)
                materials[i] = Material.PrismarineBrickSlab;
            for (int i = 14733; i <= 14738; i++)
                materials[i] = Material.DarkPrismarineSlab;
            materials[14739] = Material.SeaLantern;
            for (int i = 14740; i <= 14742; i++)
                materials[i] = Material.HayBlock;
            materials[14743] = Material.WhiteCarpet;
            materials[14744] = Material.OrangeCarpet;
            materials[14745] = Material.MagentaCarpet;
            materials[14746] = Material.LightBlueCarpet;
            materials[14747] = Material.YellowCarpet;
            materials[14748] = Material.LimeCarpet;
            materials[14749] = Material.PinkCarpet;
            materials[14750] = Material.GrayCarpet;
            materials[14751] = Material.LightGrayCarpet;
            materials[14752] = Material.CyanCarpet;
            materials[14753] = Material.PurpleCarpet;
            materials[14754] = Material.BlueCarpet;
            materials[14755] = Material.BrownCarpet;
            materials[14756] = Material.GreenCarpet;
            materials[14757] = Material.RedCarpet;
            materials[14758] = Material.BlackCarpet;
            materials[14759] = Material.Terracotta;
            materials[14760] = Material.CoalBlock;
            materials[14761] = Material.PackedIce;
            for (int i = 14762; i <= 14763; i++)
                materials[i] = Material.Sunflower;
            for (int i = 14764; i <= 14765; i++)
                materials[i] = Material.Lilac;
            for (int i = 14766; i <= 14767; i++)
                materials[i] = Material.RoseBush;
            for (int i = 14768; i <= 14769; i++)
                materials[i] = Material.Peony;
            for (int i = 14770; i <= 14771; i++)
                materials[i] = Material.TallGrass;
            for (int i = 14772; i <= 14773; i++)
                materials[i] = Material.LargeFern;
            for (int i = 14774; i <= 14789; i++)
                materials[i] = Material.WhiteBanner;
            for (int i = 14790; i <= 14805; i++)
                materials[i] = Material.OrangeBanner;
            for (int i = 14806; i <= 14821; i++)
                materials[i] = Material.MagentaBanner;
            for (int i = 14822; i <= 14837; i++)
                materials[i] = Material.LightBlueBanner;
            for (int i = 14838; i <= 14853; i++)
                materials[i] = Material.YellowBanner;
            for (int i = 14854; i <= 14869; i++)
                materials[i] = Material.LimeBanner;
            for (int i = 14870; i <= 14885; i++)
                materials[i] = Material.PinkBanner;
            for (int i = 14886; i <= 14901; i++)
                materials[i] = Material.GrayBanner;
            for (int i = 14902; i <= 14917; i++)
                materials[i] = Material.LightGrayBanner;
            for (int i = 14918; i <= 14933; i++)
                materials[i] = Material.CyanBanner;
            for (int i = 14934; i <= 14949; i++)
                materials[i] = Material.PurpleBanner;
            for (int i = 14950; i <= 14965; i++)
                materials[i] = Material.BlueBanner;
            for (int i = 14966; i <= 14981; i++)
                materials[i] = Material.BrownBanner;
            for (int i = 14982; i <= 14997; i++)
                materials[i] = Material.GreenBanner;
            for (int i = 14998; i <= 15013; i++)
                materials[i] = Material.RedBanner;
            for (int i = 15014; i <= 15029; i++)
                materials[i] = Material.BlackBanner;
            for (int i = 15030; i <= 15033; i++)
                materials[i] = Material.WhiteWallBanner;
            for (int i = 15034; i <= 15037; i++)
                materials[i] = Material.OrangeWallBanner;
            for (int i = 15038; i <= 15041; i++)
                materials[i] = Material.MagentaWallBanner;
            for (int i = 15042; i <= 15045; i++)
                materials[i] = Material.LightBlueWallBanner;
            for (int i = 15046; i <= 15049; i++)
                materials[i] = Material.YellowWallBanner;
            for (int i = 15050; i <= 15053; i++)
                materials[i] = Material.LimeWallBanner;
            for (int i = 15054; i <= 15057; i++)
                materials[i] = Material.PinkWallBanner;
            for (int i = 15058; i <= 15061; i++)
                materials[i] = Material.GrayWallBanner;
            for (int i = 15062; i <= 15065; i++)
                materials[i] = Material.LightGrayWallBanner;
            for (int i = 15066; i <= 15069; i++)
                materials[i] = Material.CyanWallBanner;
            for (int i = 15070; i <= 15073; i++)
                materials[i] = Material.PurpleWallBanner;
            for (int i = 15074; i <= 15077; i++)
                materials[i] = Material.BlueWallBanner;
            for (int i = 15078; i <= 15081; i++)
                materials[i] = Material.BrownWallBanner;
            for (int i = 15082; i <= 15085; i++)
                materials[i] = Material.GreenWallBanner;
            for (int i = 15086; i <= 15089; i++)
                materials[i] = Material.RedWallBanner;
            for (int i = 15090; i <= 15093; i++)
                materials[i] = Material.BlackWallBanner;
            materials[15094] = Material.RedSandstone;
            materials[15095] = Material.ChiseledRedSandstone;
            materials[15096] = Material.CutRedSandstone;
            for (int i = 15097; i <= 15176; i++)
                materials[i] = Material.RedSandstoneStairs;
            for (int i = 15177; i <= 15182; i++)
                materials[i] = Material.OakSlab;
            for (int i = 15183; i <= 15188; i++)
                materials[i] = Material.SpruceSlab;
            for (int i = 15189; i <= 15194; i++)
                materials[i] = Material.BirchSlab;
            for (int i = 15195; i <= 15200; i++)
                materials[i] = Material.JungleSlab;
            for (int i = 15201; i <= 15206; i++)
                materials[i] = Material.AcaciaSlab;
            for (int i = 15207; i <= 15212; i++)
                materials[i] = Material.CherrySlab;
            for (int i = 15213; i <= 15218; i++)
                materials[i] = Material.DarkOakSlab;
            for (int i = 15219; i <= 15224; i++)
                materials[i] = Material.PaleOakSlab;
            for (int i = 15225; i <= 15230; i++)
                materials[i] = Material.MangroveSlab;
            for (int i = 15231; i <= 15236; i++)
                materials[i] = Material.PoplarSlab;
            for (int i = 15237; i <= 15242; i++)
                materials[i] = Material.BambooSlab;
            for (int i = 15243; i <= 15248; i++)
                materials[i] = Material.BambooMosaicSlab;
            for (int i = 15249; i <= 15254; i++)
                materials[i] = Material.StoneSlab;
            for (int i = 15255; i <= 15260; i++)
                materials[i] = Material.SandstoneSlab;
            for (int i = 15261; i <= 15266; i++)
                materials[i] = Material.CutSandstoneSlab;
            for (int i = 15267; i <= 15272; i++)
                materials[i] = Material.PetrifiedOakSlab;
            for (int i = 15273; i <= 15278; i++)
                materials[i] = Material.CobblestoneSlab;
            for (int i = 15279; i <= 15284; i++)
                materials[i] = Material.BrickSlab;
            for (int i = 15285; i <= 15290; i++)
                materials[i] = Material.StoneBrickSlab;
            for (int i = 15291; i <= 15296; i++)
                materials[i] = Material.MudBrickSlab;
            for (int i = 15297; i <= 15302; i++)
                materials[i] = Material.NetherBrickSlab;
            for (int i = 15303; i <= 15308; i++)
                materials[i] = Material.QuartzSlab;
            for (int i = 15309; i <= 15314; i++)
                materials[i] = Material.RedSandstoneSlab;
            for (int i = 15315; i <= 15320; i++)
                materials[i] = Material.CutRedSandstoneSlab;
            materials[15321] = Material.SmoothStone;
            for (int i = 15322; i <= 15327; i++)
                materials[i] = Material.SmoothStoneSlab;
            materials[15328] = Material.SmoothSandstone;
            materials[15329] = Material.SmoothQuartz;
            materials[15330] = Material.SmoothRedSandstone;
            for (int i = 15331; i <= 15362; i++)
                materials[i] = Material.SpruceFenceGate;
            for (int i = 15363; i <= 15394; i++)
                materials[i] = Material.BirchFenceGate;
            for (int i = 15395; i <= 15426; i++)
                materials[i] = Material.JungleFenceGate;
            for (int i = 15427; i <= 15458; i++)
                materials[i] = Material.AcaciaFenceGate;
            for (int i = 15459; i <= 15490; i++)
                materials[i] = Material.CherryFenceGate;
            for (int i = 15491; i <= 15522; i++)
                materials[i] = Material.DarkOakFenceGate;
            for (int i = 15523; i <= 15554; i++)
                materials[i] = Material.PaleOakFenceGate;
            for (int i = 15555; i <= 15586; i++)
                materials[i] = Material.MangroveFenceGate;
            for (int i = 15587; i <= 15618; i++)
                materials[i] = Material.PoplarFenceGate;
            for (int i = 15619; i <= 15650; i++)
                materials[i] = Material.BambooFenceGate;
            for (int i = 15651; i <= 15682; i++)
                materials[i] = Material.SpruceFence;
            for (int i = 15683; i <= 15714; i++)
                materials[i] = Material.BirchFence;
            for (int i = 15715; i <= 15746; i++)
                materials[i] = Material.JungleFence;
            for (int i = 15747; i <= 15778; i++)
                materials[i] = Material.AcaciaFence;
            for (int i = 15779; i <= 15810; i++)
                materials[i] = Material.CherryFence;
            for (int i = 15811; i <= 15842; i++)
                materials[i] = Material.DarkOakFence;
            for (int i = 15843; i <= 15874; i++)
                materials[i] = Material.PaleOakFence;
            for (int i = 15875; i <= 15906; i++)
                materials[i] = Material.MangroveFence;
            for (int i = 15907; i <= 15938; i++)
                materials[i] = Material.PoplarFence;
            for (int i = 15939; i <= 15970; i++)
                materials[i] = Material.BambooFence;
            for (int i = 15971; i <= 16034; i++)
                materials[i] = Material.SpruceDoor;
            for (int i = 16035; i <= 16098; i++)
                materials[i] = Material.BirchDoor;
            for (int i = 16099; i <= 16162; i++)
                materials[i] = Material.JungleDoor;
            for (int i = 16163; i <= 16226; i++)
                materials[i] = Material.AcaciaDoor;
            for (int i = 16227; i <= 16290; i++)
                materials[i] = Material.CherryDoor;
            for (int i = 16291; i <= 16354; i++)
                materials[i] = Material.DarkOakDoor;
            for (int i = 16355; i <= 16418; i++)
                materials[i] = Material.PaleOakDoor;
            for (int i = 16419; i <= 16482; i++)
                materials[i] = Material.MangroveDoor;
            for (int i = 16483; i <= 16546; i++)
                materials[i] = Material.PoplarDoor;
            for (int i = 16547; i <= 16610; i++)
                materials[i] = Material.BambooDoor;
            for (int i = 16611; i <= 16616; i++)
                materials[i] = Material.EndRod;
            for (int i = 16617; i <= 16680; i++)
                materials[i] = Material.ChorusPlant;
            for (int i = 16681; i <= 16686; i++)
                materials[i] = Material.ChorusFlower;
            materials[16687] = Material.PurpurBlock;
            for (int i = 16688; i <= 16693; i++)
                materials[i] = Material.PurpurSlab;
            for (int i = 16694; i <= 16696; i++)
                materials[i] = Material.PurpurPillar;
            for (int i = 16697; i <= 16776; i++)
                materials[i] = Material.PurpurStairs;
            materials[16777] = Material.EndStoneBricks;
            for (int i = 16778; i <= 16779; i++)
                materials[i] = Material.TorchflowerCrop;
            for (int i = 16780; i <= 16789; i++)
                materials[i] = Material.PitcherCrop;
            for (int i = 16790; i <= 16791; i++)
                materials[i] = Material.PitcherPlant;
            for (int i = 16792; i <= 16795; i++)
                materials[i] = Material.Beetroots;
            materials[16796] = Material.DirtPath;
            materials[16797] = Material.EndGateway;
            for (int i = 16798; i <= 16809; i++)
                materials[i] = Material.RepeatingCommandBlock;
            for (int i = 16810; i <= 16821; i++)
                materials[i] = Material.ChainCommandBlock;
            for (int i = 16822; i <= 16825; i++)
                materials[i] = Material.FrostedIce;
            materials[16826] = Material.MagmaBlock;
            materials[16827] = Material.NetherWartBlock;
            materials[16828] = Material.RedNetherBricks;
            for (int i = 16829; i <= 16831; i++)
                materials[i] = Material.BoneBlock;
            materials[16832] = Material.StructureVoid;
            for (int i = 16833; i <= 16844; i++)
                materials[i] = Material.Observer;
            for (int i = 16845; i <= 16850; i++)
                materials[i] = Material.ShulkerBox;
            for (int i = 16851; i <= 16856; i++)
                materials[i] = Material.WhiteShulkerBox;
            for (int i = 16857; i <= 16862; i++)
                materials[i] = Material.OrangeShulkerBox;
            for (int i = 16863; i <= 16868; i++)
                materials[i] = Material.MagentaShulkerBox;
            for (int i = 16869; i <= 16874; i++)
                materials[i] = Material.LightBlueShulkerBox;
            for (int i = 16875; i <= 16880; i++)
                materials[i] = Material.YellowShulkerBox;
            for (int i = 16881; i <= 16886; i++)
                materials[i] = Material.LimeShulkerBox;
            for (int i = 16887; i <= 16892; i++)
                materials[i] = Material.PinkShulkerBox;
            for (int i = 16893; i <= 16898; i++)
                materials[i] = Material.GrayShulkerBox;
            for (int i = 16899; i <= 16904; i++)
                materials[i] = Material.LightGrayShulkerBox;
            for (int i = 16905; i <= 16910; i++)
                materials[i] = Material.CyanShulkerBox;
            for (int i = 16911; i <= 16916; i++)
                materials[i] = Material.PurpleShulkerBox;
            for (int i = 16917; i <= 16922; i++)
                materials[i] = Material.BlueShulkerBox;
            for (int i = 16923; i <= 16928; i++)
                materials[i] = Material.BrownShulkerBox;
            for (int i = 16929; i <= 16934; i++)
                materials[i] = Material.GreenShulkerBox;
            for (int i = 16935; i <= 16940; i++)
                materials[i] = Material.RedShulkerBox;
            for (int i = 16941; i <= 16946; i++)
                materials[i] = Material.BlackShulkerBox;
            for (int i = 16947; i <= 16950; i++)
                materials[i] = Material.WhiteGlazedTerracotta;
            for (int i = 16951; i <= 16954; i++)
                materials[i] = Material.OrangeGlazedTerracotta;
            for (int i = 16955; i <= 16958; i++)
                materials[i] = Material.MagentaGlazedTerracotta;
            for (int i = 16959; i <= 16962; i++)
                materials[i] = Material.LightBlueGlazedTerracotta;
            for (int i = 16963; i <= 16966; i++)
                materials[i] = Material.YellowGlazedTerracotta;
            for (int i = 16967; i <= 16970; i++)
                materials[i] = Material.LimeGlazedTerracotta;
            for (int i = 16971; i <= 16974; i++)
                materials[i] = Material.PinkGlazedTerracotta;
            for (int i = 16975; i <= 16978; i++)
                materials[i] = Material.GrayGlazedTerracotta;
            for (int i = 16979; i <= 16982; i++)
                materials[i] = Material.LightGrayGlazedTerracotta;
            for (int i = 16983; i <= 16986; i++)
                materials[i] = Material.CyanGlazedTerracotta;
            for (int i = 16987; i <= 16990; i++)
                materials[i] = Material.PurpleGlazedTerracotta;
            for (int i = 16991; i <= 16994; i++)
                materials[i] = Material.BlueGlazedTerracotta;
            for (int i = 16995; i <= 16998; i++)
                materials[i] = Material.BrownGlazedTerracotta;
            for (int i = 16999; i <= 17002; i++)
                materials[i] = Material.GreenGlazedTerracotta;
            for (int i = 17003; i <= 17006; i++)
                materials[i] = Material.RedGlazedTerracotta;
            for (int i = 17007; i <= 17010; i++)
                materials[i] = Material.BlackGlazedTerracotta;
            materials[17011] = Material.WhiteConcrete;
            materials[17012] = Material.OrangeConcrete;
            materials[17013] = Material.MagentaConcrete;
            materials[17014] = Material.LightBlueConcrete;
            materials[17015] = Material.YellowConcrete;
            materials[17016] = Material.LimeConcrete;
            materials[17017] = Material.PinkConcrete;
            materials[17018] = Material.GrayConcrete;
            materials[17019] = Material.LightGrayConcrete;
            materials[17020] = Material.CyanConcrete;
            materials[17021] = Material.PurpleConcrete;
            materials[17022] = Material.BlueConcrete;
            materials[17023] = Material.BrownConcrete;
            materials[17024] = Material.GreenConcrete;
            materials[17025] = Material.RedConcrete;
            materials[17026] = Material.BlackConcrete;
            for (int i = 17027; i <= 17106; i++)
                materials[i] = Material.WhiteConcreteStairs;
            for (int i = 17107; i <= 17186; i++)
                materials[i] = Material.OrangeConcreteStairs;
            for (int i = 17187; i <= 17266; i++)
                materials[i] = Material.MagentaConcreteStairs;
            for (int i = 17267; i <= 17346; i++)
                materials[i] = Material.LightBlueConcreteStairs;
            for (int i = 17347; i <= 17426; i++)
                materials[i] = Material.YellowConcreteStairs;
            for (int i = 17427; i <= 17506; i++)
                materials[i] = Material.LimeConcreteStairs;
            for (int i = 17507; i <= 17586; i++)
                materials[i] = Material.PinkConcreteStairs;
            for (int i = 17587; i <= 17666; i++)
                materials[i] = Material.GrayConcreteStairs;
            for (int i = 17667; i <= 17746; i++)
                materials[i] = Material.LightGrayConcreteStairs;
            for (int i = 17747; i <= 17826; i++)
                materials[i] = Material.CyanConcreteStairs;
            for (int i = 17827; i <= 17906; i++)
                materials[i] = Material.PurpleConcreteStairs;
            for (int i = 17907; i <= 17986; i++)
                materials[i] = Material.BlueConcreteStairs;
            for (int i = 17987; i <= 18066; i++)
                materials[i] = Material.BrownConcreteStairs;
            for (int i = 18067; i <= 18146; i++)
                materials[i] = Material.GreenConcreteStairs;
            for (int i = 18147; i <= 18226; i++)
                materials[i] = Material.RedConcreteStairs;
            for (int i = 18227; i <= 18306; i++)
                materials[i] = Material.BlackConcreteStairs;
            for (int i = 18307; i <= 18312; i++)
                materials[i] = Material.WhiteConcreteSlab;
            for (int i = 18313; i <= 18318; i++)
                materials[i] = Material.OrangeConcreteSlab;
            for (int i = 18319; i <= 18324; i++)
                materials[i] = Material.MagentaConcreteSlab;
            for (int i = 18325; i <= 18330; i++)
                materials[i] = Material.LightBlueConcreteSlab;
            for (int i = 18331; i <= 18336; i++)
                materials[i] = Material.YellowConcreteSlab;
            for (int i = 18337; i <= 18342; i++)
                materials[i] = Material.LimeConcreteSlab;
            for (int i = 18343; i <= 18348; i++)
                materials[i] = Material.PinkConcreteSlab;
            for (int i = 18349; i <= 18354; i++)
                materials[i] = Material.GrayConcreteSlab;
            for (int i = 18355; i <= 18360; i++)
                materials[i] = Material.LightGrayConcreteSlab;
            for (int i = 18361; i <= 18366; i++)
                materials[i] = Material.CyanConcreteSlab;
            for (int i = 18367; i <= 18372; i++)
                materials[i] = Material.PurpleConcreteSlab;
            for (int i = 18373; i <= 18378; i++)
                materials[i] = Material.BlueConcreteSlab;
            for (int i = 18379; i <= 18384; i++)
                materials[i] = Material.BrownConcreteSlab;
            for (int i = 18385; i <= 18390; i++)
                materials[i] = Material.GreenConcreteSlab;
            for (int i = 18391; i <= 18396; i++)
                materials[i] = Material.RedConcreteSlab;
            for (int i = 18397; i <= 18402; i++)
                materials[i] = Material.BlackConcreteSlab;
            materials[18403] = Material.WhiteConcretePowder;
            materials[18404] = Material.OrangeConcretePowder;
            materials[18405] = Material.MagentaConcretePowder;
            materials[18406] = Material.LightBlueConcretePowder;
            materials[18407] = Material.YellowConcretePowder;
            materials[18408] = Material.LimeConcretePowder;
            materials[18409] = Material.PinkConcretePowder;
            materials[18410] = Material.GrayConcretePowder;
            materials[18411] = Material.LightGrayConcretePowder;
            materials[18412] = Material.CyanConcretePowder;
            materials[18413] = Material.PurpleConcretePowder;
            materials[18414] = Material.BlueConcretePowder;
            materials[18415] = Material.BrownConcretePowder;
            materials[18416] = Material.GreenConcretePowder;
            materials[18417] = Material.RedConcretePowder;
            materials[18418] = Material.BlackConcretePowder;
            for (int i = 18419; i <= 18444; i++)
                materials[i] = Material.Kelp;
            materials[18445] = Material.KelpPlant;
            materials[18446] = Material.DriedKelpBlock;
            for (int i = 18447; i <= 18458; i++)
                materials[i] = Material.TurtleEgg;
            for (int i = 18459; i <= 18461; i++)
                materials[i] = Material.SnifferEgg;
            for (int i = 18462; i <= 18493; i++)
                materials[i] = Material.DriedGhast;
            materials[18494] = Material.DeadTubeCoralBlock;
            materials[18495] = Material.DeadBrainCoralBlock;
            materials[18496] = Material.DeadBubbleCoralBlock;
            materials[18497] = Material.DeadFireCoralBlock;
            materials[18498] = Material.DeadHornCoralBlock;
            materials[18499] = Material.TubeCoralBlock;
            materials[18500] = Material.BrainCoralBlock;
            materials[18501] = Material.BubbleCoralBlock;
            materials[18502] = Material.FireCoralBlock;
            materials[18503] = Material.HornCoralBlock;
            for (int i = 18504; i <= 18505; i++)
                materials[i] = Material.DeadTubeCoral;
            for (int i = 18506; i <= 18507; i++)
                materials[i] = Material.DeadBrainCoral;
            for (int i = 18508; i <= 18509; i++)
                materials[i] = Material.DeadBubbleCoral;
            for (int i = 18510; i <= 18511; i++)
                materials[i] = Material.DeadFireCoral;
            for (int i = 18512; i <= 18513; i++)
                materials[i] = Material.DeadHornCoral;
            for (int i = 18514; i <= 18515; i++)
                materials[i] = Material.TubeCoral;
            for (int i = 18516; i <= 18517; i++)
                materials[i] = Material.BrainCoral;
            for (int i = 18518; i <= 18519; i++)
                materials[i] = Material.BubbleCoral;
            for (int i = 18520; i <= 18521; i++)
                materials[i] = Material.FireCoral;
            for (int i = 18522; i <= 18523; i++)
                materials[i] = Material.HornCoral;
            for (int i = 18524; i <= 18525; i++)
                materials[i] = Material.DeadTubeCoralFan;
            for (int i = 18526; i <= 18527; i++)
                materials[i] = Material.DeadBrainCoralFan;
            for (int i = 18528; i <= 18529; i++)
                materials[i] = Material.DeadBubbleCoralFan;
            for (int i = 18530; i <= 18531; i++)
                materials[i] = Material.DeadFireCoralFan;
            for (int i = 18532; i <= 18533; i++)
                materials[i] = Material.DeadHornCoralFan;
            for (int i = 18534; i <= 18535; i++)
                materials[i] = Material.TubeCoralFan;
            for (int i = 18536; i <= 18537; i++)
                materials[i] = Material.BrainCoralFan;
            for (int i = 18538; i <= 18539; i++)
                materials[i] = Material.BubbleCoralFan;
            for (int i = 18540; i <= 18541; i++)
                materials[i] = Material.FireCoralFan;
            for (int i = 18542; i <= 18543; i++)
                materials[i] = Material.HornCoralFan;
            for (int i = 18544; i <= 18551; i++)
                materials[i] = Material.DeadTubeCoralWallFan;
            for (int i = 18552; i <= 18559; i++)
                materials[i] = Material.DeadBrainCoralWallFan;
            for (int i = 18560; i <= 18567; i++)
                materials[i] = Material.DeadBubbleCoralWallFan;
            for (int i = 18568; i <= 18575; i++)
                materials[i] = Material.DeadFireCoralWallFan;
            for (int i = 18576; i <= 18583; i++)
                materials[i] = Material.DeadHornCoralWallFan;
            for (int i = 18584; i <= 18591; i++)
                materials[i] = Material.TubeCoralWallFan;
            for (int i = 18592; i <= 18599; i++)
                materials[i] = Material.BrainCoralWallFan;
            for (int i = 18600; i <= 18607; i++)
                materials[i] = Material.BubbleCoralWallFan;
            for (int i = 18608; i <= 18615; i++)
                materials[i] = Material.FireCoralWallFan;
            for (int i = 18616; i <= 18623; i++)
                materials[i] = Material.HornCoralWallFan;
            for (int i = 18624; i <= 18631; i++)
                materials[i] = Material.SeaPickle;
            materials[18632] = Material.BlueIce;
            for (int i = 18633; i <= 18634; i++)
                materials[i] = Material.Conduit;
            materials[18635] = Material.BambooSapling;
            for (int i = 18636; i <= 18647; i++)
                materials[i] = Material.Bamboo;
            materials[18648] = Material.PottedBamboo;
            materials[18649] = Material.VoidAir;
            materials[18650] = Material.CaveAir;
            for (int i = 18651; i <= 18652; i++)
                materials[i] = Material.BubbleColumn;
            for (int i = 18653; i <= 18732; i++)
                materials[i] = Material.PolishedGraniteStairs;
            for (int i = 18733; i <= 18812; i++)
                materials[i] = Material.SmoothRedSandstoneStairs;
            for (int i = 18813; i <= 18892; i++)
                materials[i] = Material.MossyStoneBrickStairs;
            for (int i = 18893; i <= 18972; i++)
                materials[i] = Material.PolishedDioriteStairs;
            for (int i = 18973; i <= 19052; i++)
                materials[i] = Material.MossyCobblestoneStairs;
            for (int i = 19053; i <= 19132; i++)
                materials[i] = Material.EndStoneBrickStairs;
            for (int i = 19133; i <= 19212; i++)
                materials[i] = Material.StoneStairs;
            for (int i = 19213; i <= 19292; i++)
                materials[i] = Material.SmoothSandstoneStairs;
            for (int i = 19293; i <= 19372; i++)
                materials[i] = Material.SmoothQuartzStairs;
            for (int i = 19373; i <= 19452; i++)
                materials[i] = Material.GraniteStairs;
            for (int i = 19453; i <= 19532; i++)
                materials[i] = Material.AndesiteStairs;
            for (int i = 19533; i <= 19612; i++)
                materials[i] = Material.RedNetherBrickStairs;
            for (int i = 19613; i <= 19692; i++)
                materials[i] = Material.PolishedAndesiteStairs;
            for (int i = 19693; i <= 19772; i++)
                materials[i] = Material.DioriteStairs;
            for (int i = 19773; i <= 19778; i++)
                materials[i] = Material.PolishedGraniteSlab;
            for (int i = 19779; i <= 19784; i++)
                materials[i] = Material.SmoothRedSandstoneSlab;
            for (int i = 19785; i <= 19790; i++)
                materials[i] = Material.MossyStoneBrickSlab;
            for (int i = 19791; i <= 19796; i++)
                materials[i] = Material.PolishedDioriteSlab;
            for (int i = 19797; i <= 19802; i++)
                materials[i] = Material.MossyCobblestoneSlab;
            for (int i = 19803; i <= 19808; i++)
                materials[i] = Material.EndStoneBrickSlab;
            for (int i = 19809; i <= 19814; i++)
                materials[i] = Material.SmoothSandstoneSlab;
            for (int i = 19815; i <= 19820; i++)
                materials[i] = Material.SmoothQuartzSlab;
            for (int i = 19821; i <= 19826; i++)
                materials[i] = Material.GraniteSlab;
            for (int i = 19827; i <= 19832; i++)
                materials[i] = Material.AndesiteSlab;
            for (int i = 19833; i <= 19838; i++)
                materials[i] = Material.RedNetherBrickSlab;
            for (int i = 19839; i <= 19844; i++)
                materials[i] = Material.PolishedAndesiteSlab;
            for (int i = 19845; i <= 19850; i++)
                materials[i] = Material.DioriteSlab;
            for (int i = 19851; i <= 20174; i++)
                materials[i] = Material.BrickWall;
            for (int i = 20175; i <= 20498; i++)
                materials[i] = Material.PrismarineWall;
            for (int i = 20499; i <= 20822; i++)
                materials[i] = Material.RedSandstoneWall;
            for (int i = 20823; i <= 21146; i++)
                materials[i] = Material.MossyStoneBrickWall;
            for (int i = 21147; i <= 21470; i++)
                materials[i] = Material.GraniteWall;
            for (int i = 21471; i <= 21794; i++)
                materials[i] = Material.StoneBrickWall;
            for (int i = 21795; i <= 22118; i++)
                materials[i] = Material.MudBrickWall;
            for (int i = 22119; i <= 22442; i++)
                materials[i] = Material.NetherBrickWall;
            for (int i = 22443; i <= 22766; i++)
                materials[i] = Material.AndesiteWall;
            for (int i = 22767; i <= 23090; i++)
                materials[i] = Material.RedNetherBrickWall;
            for (int i = 23091; i <= 23414; i++)
                materials[i] = Material.SandstoneWall;
            for (int i = 23415; i <= 23738; i++)
                materials[i] = Material.EndStoneBrickWall;
            for (int i = 23739; i <= 24062; i++)
                materials[i] = Material.DioriteWall;
            for (int i = 24063; i <= 24094; i++)
                materials[i] = Material.Scaffolding;
            for (int i = 24095; i <= 24098; i++)
                materials[i] = Material.Loom;
            for (int i = 24099; i <= 24110; i++)
                materials[i] = Material.Barrel;
            for (int i = 24111; i <= 24118; i++)
                materials[i] = Material.Smoker;
            for (int i = 24119; i <= 24126; i++)
                materials[i] = Material.BlastFurnace;
            materials[24127] = Material.CartographyTable;
            materials[24128] = Material.FletchingTable;
            for (int i = 24129; i <= 24140; i++)
                materials[i] = Material.Grindstone;
            for (int i = 24141; i <= 24156; i++)
                materials[i] = Material.Lectern;
            materials[24157] = Material.SmithingTable;
            for (int i = 24158; i <= 24161; i++)
                materials[i] = Material.Stonecutter;
            for (int i = 24162; i <= 24193; i++)
                materials[i] = Material.Bell;
            for (int i = 24194; i <= 24197; i++)
                materials[i] = Material.Lantern;
            for (int i = 24198; i <= 24201; i++)
                materials[i] = Material.SoulLantern;
            for (int i = 24202; i <= 24205; i++)
                materials[i] = Material.CopperLantern;
            for (int i = 24206; i <= 24209; i++)
                materials[i] = Material.ExposedCopperLantern;
            for (int i = 24210; i <= 24213; i++)
                materials[i] = Material.WeatheredCopperLantern;
            for (int i = 24214; i <= 24217; i++)
                materials[i] = Material.OxidizedCopperLantern;
            for (int i = 24218; i <= 24221; i++)
                materials[i] = Material.WaxedCopperLantern;
            for (int i = 24222; i <= 24225; i++)
                materials[i] = Material.WaxedExposedCopperLantern;
            for (int i = 24226; i <= 24229; i++)
                materials[i] = Material.WaxedWeatheredCopperLantern;
            for (int i = 24230; i <= 24233; i++)
                materials[i] = Material.WaxedOxidizedCopperLantern;
            for (int i = 24234; i <= 24265; i++)
                materials[i] = Material.Campfire;
            for (int i = 24266; i <= 24297; i++)
                materials[i] = Material.SoulCampfire;
            for (int i = 24298; i <= 24301; i++)
                materials[i] = Material.SweetBerryBush;
            for (int i = 24302; i <= 24304; i++)
                materials[i] = Material.WarpedStem;
            for (int i = 24305; i <= 24307; i++)
                materials[i] = Material.StrippedWarpedStem;
            for (int i = 24308; i <= 24310; i++)
                materials[i] = Material.WarpedHyphae;
            for (int i = 24311; i <= 24313; i++)
                materials[i] = Material.StrippedWarpedHyphae;
            materials[24314] = Material.WarpedNylium;
            materials[24315] = Material.WarpedFungus;
            materials[24316] = Material.WarpedWartBlock;
            materials[24317] = Material.WarpedRoots;
            materials[24318] = Material.NetherSprouts;
            for (int i = 24319; i <= 24321; i++)
                materials[i] = Material.CrimsonStem;
            for (int i = 24322; i <= 24324; i++)
                materials[i] = Material.StrippedCrimsonStem;
            for (int i = 24325; i <= 24327; i++)
                materials[i] = Material.CrimsonHyphae;
            for (int i = 24328; i <= 24330; i++)
                materials[i] = Material.StrippedCrimsonHyphae;
            materials[24331] = Material.CrimsonNylium;
            materials[24332] = Material.CrimsonFungus;
            materials[24333] = Material.Shroomlight;
            for (int i = 24334; i <= 24359; i++)
                materials[i] = Material.WeepingVines;
            materials[24360] = Material.WeepingVinesPlant;
            for (int i = 24361; i <= 24386; i++)
                materials[i] = Material.TwistingVines;
            materials[24387] = Material.TwistingVinesPlant;
            materials[24388] = Material.CrimsonRoots;
            materials[24389] = Material.CrimsonPlanks;
            materials[24390] = Material.WarpedPlanks;
            for (int i = 24391; i <= 24396; i++)
                materials[i] = Material.CrimsonSlab;
            for (int i = 24397; i <= 24402; i++)
                materials[i] = Material.WarpedSlab;
            for (int i = 24403; i <= 24404; i++)
                materials[i] = Material.CrimsonPressurePlate;
            for (int i = 24405; i <= 24406; i++)
                materials[i] = Material.WarpedPressurePlate;
            for (int i = 24407; i <= 24438; i++)
                materials[i] = Material.CrimsonFence;
            for (int i = 24439; i <= 24470; i++)
                materials[i] = Material.WarpedFence;
            for (int i = 24471; i <= 24534; i++)
                materials[i] = Material.CrimsonTrapdoor;
            for (int i = 24535; i <= 24598; i++)
                materials[i] = Material.WarpedTrapdoor;
            for (int i = 24599; i <= 24630; i++)
                materials[i] = Material.CrimsonFenceGate;
            for (int i = 24631; i <= 24662; i++)
                materials[i] = Material.WarpedFenceGate;
            for (int i = 24663; i <= 24742; i++)
                materials[i] = Material.CrimsonStairs;
            for (int i = 24743; i <= 24822; i++)
                materials[i] = Material.WarpedStairs;
            for (int i = 24823; i <= 24846; i++)
                materials[i] = Material.CrimsonButton;
            for (int i = 24847; i <= 24870; i++)
                materials[i] = Material.WarpedButton;
            for (int i = 24871; i <= 24934; i++)
                materials[i] = Material.CrimsonDoor;
            for (int i = 24935; i <= 24998; i++)
                materials[i] = Material.WarpedDoor;
            for (int i = 24999; i <= 25030; i++)
                materials[i] = Material.CrimsonSign;
            for (int i = 25031; i <= 25062; i++)
                materials[i] = Material.WarpedSign;
            for (int i = 25063; i <= 25070; i++)
                materials[i] = Material.CrimsonWallSign;
            for (int i = 25071; i <= 25078; i++)
                materials[i] = Material.WarpedWallSign;
            for (int i = 25079; i <= 25082; i++)
                materials[i] = Material.StructureBlock;
            for (int i = 25083; i <= 25094; i++)
                materials[i] = Material.Jigsaw;
            for (int i = 25095; i <= 25098; i++)
                materials[i] = Material.TestBlock;
            materials[25099] = Material.TestInstanceBlock;
            for (int i = 25100; i <= 25108; i++)
                materials[i] = Material.Composter;
            for (int i = 25109; i <= 25124; i++)
                materials[i] = Material.Target;
            for (int i = 25125; i <= 25148; i++)
                materials[i] = Material.BeeNest;
            for (int i = 25149; i <= 25172; i++)
                materials[i] = Material.Beehive;
            materials[25173] = Material.HoneyBlock;
            materials[25174] = Material.HoneycombBlock;
            materials[25175] = Material.NetheriteBlock;
            materials[25176] = Material.AncientDebris;
            materials[25177] = Material.CryingObsidian;
            for (int i = 25178; i <= 25182; i++)
                materials[i] = Material.RespawnAnchor;
            materials[25183] = Material.PottedCrimsonFungus;
            materials[25184] = Material.PottedWarpedFungus;
            materials[25185] = Material.PottedCrimsonRoots;
            materials[25186] = Material.PottedWarpedRoots;
            materials[25187] = Material.Lodestone;
            materials[25188] = Material.Blackstone;
            for (int i = 25189; i <= 25268; i++)
                materials[i] = Material.BlackstoneStairs;
            for (int i = 25269; i <= 25592; i++)
                materials[i] = Material.BlackstoneWall;
            for (int i = 25593; i <= 25598; i++)
                materials[i] = Material.BlackstoneSlab;
            materials[25599] = Material.PolishedBlackstone;
            materials[25600] = Material.PolishedBlackstoneBricks;
            materials[25601] = Material.CrackedPolishedBlackstoneBricks;
            materials[25602] = Material.ChiseledPolishedBlackstone;
            for (int i = 25603; i <= 25608; i++)
                materials[i] = Material.PolishedBlackstoneBrickSlab;
            for (int i = 25609; i <= 25688; i++)
                materials[i] = Material.PolishedBlackstoneBrickStairs;
            for (int i = 25689; i <= 26012; i++)
                materials[i] = Material.PolishedBlackstoneBrickWall;
            materials[26013] = Material.GildedBlackstone;
            for (int i = 26014; i <= 26093; i++)
                materials[i] = Material.PolishedBlackstoneStairs;
            for (int i = 26094; i <= 26099; i++)
                materials[i] = Material.PolishedBlackstoneSlab;
            for (int i = 26100; i <= 26101; i++)
                materials[i] = Material.PolishedBlackstonePressurePlate;
            for (int i = 26102; i <= 26125; i++)
                materials[i] = Material.PolishedBlackstoneButton;
            for (int i = 26126; i <= 26449; i++)
                materials[i] = Material.PolishedBlackstoneWall;
            materials[26450] = Material.ChiseledNetherBricks;
            materials[26451] = Material.CrackedNetherBricks;
            materials[26452] = Material.QuartzBricks;
            for (int i = 26453; i <= 26468; i++)
                materials[i] = Material.Candle;
            for (int i = 26469; i <= 26484; i++)
                materials[i] = Material.WhiteCandle;
            for (int i = 26485; i <= 26500; i++)
                materials[i] = Material.OrangeCandle;
            for (int i = 26501; i <= 26516; i++)
                materials[i] = Material.MagentaCandle;
            for (int i = 26517; i <= 26532; i++)
                materials[i] = Material.LightBlueCandle;
            for (int i = 26533; i <= 26548; i++)
                materials[i] = Material.YellowCandle;
            for (int i = 26549; i <= 26564; i++)
                materials[i] = Material.LimeCandle;
            for (int i = 26565; i <= 26580; i++)
                materials[i] = Material.PinkCandle;
            for (int i = 26581; i <= 26596; i++)
                materials[i] = Material.GrayCandle;
            for (int i = 26597; i <= 26612; i++)
                materials[i] = Material.LightGrayCandle;
            for (int i = 26613; i <= 26628; i++)
                materials[i] = Material.CyanCandle;
            for (int i = 26629; i <= 26644; i++)
                materials[i] = Material.PurpleCandle;
            for (int i = 26645; i <= 26660; i++)
                materials[i] = Material.BlueCandle;
            for (int i = 26661; i <= 26676; i++)
                materials[i] = Material.BrownCandle;
            for (int i = 26677; i <= 26692; i++)
                materials[i] = Material.GreenCandle;
            for (int i = 26693; i <= 26708; i++)
                materials[i] = Material.RedCandle;
            for (int i = 26709; i <= 26724; i++)
                materials[i] = Material.BlackCandle;
            for (int i = 26725; i <= 26726; i++)
                materials[i] = Material.CandleCake;
            for (int i = 26727; i <= 26728; i++)
                materials[i] = Material.WhiteCandleCake;
            for (int i = 26729; i <= 26730; i++)
                materials[i] = Material.OrangeCandleCake;
            for (int i = 26731; i <= 26732; i++)
                materials[i] = Material.MagentaCandleCake;
            for (int i = 26733; i <= 26734; i++)
                materials[i] = Material.LightBlueCandleCake;
            for (int i = 26735; i <= 26736; i++)
                materials[i] = Material.YellowCandleCake;
            for (int i = 26737; i <= 26738; i++)
                materials[i] = Material.LimeCandleCake;
            for (int i = 26739; i <= 26740; i++)
                materials[i] = Material.PinkCandleCake;
            for (int i = 26741; i <= 26742; i++)
                materials[i] = Material.GrayCandleCake;
            for (int i = 26743; i <= 26744; i++)
                materials[i] = Material.LightGrayCandleCake;
            for (int i = 26745; i <= 26746; i++)
                materials[i] = Material.CyanCandleCake;
            for (int i = 26747; i <= 26748; i++)
                materials[i] = Material.PurpleCandleCake;
            for (int i = 26749; i <= 26750; i++)
                materials[i] = Material.BlueCandleCake;
            for (int i = 26751; i <= 26752; i++)
                materials[i] = Material.BrownCandleCake;
            for (int i = 26753; i <= 26754; i++)
                materials[i] = Material.GreenCandleCake;
            for (int i = 26755; i <= 26756; i++)
                materials[i] = Material.RedCandleCake;
            for (int i = 26757; i <= 26758; i++)
                materials[i] = Material.BlackCandleCake;
            materials[26759] = Material.AmethystBlock;
            materials[26760] = Material.BuddingAmethyst;
            for (int i = 26761; i <= 26772; i++)
                materials[i] = Material.AmethystCluster;
            for (int i = 26773; i <= 26784; i++)
                materials[i] = Material.LargeAmethystBud;
            for (int i = 26785; i <= 26796; i++)
                materials[i] = Material.MediumAmethystBud;
            for (int i = 26797; i <= 26808; i++)
                materials[i] = Material.SmallAmethystBud;
            materials[26809] = Material.Tuff;
            for (int i = 26810; i <= 26815; i++)
                materials[i] = Material.TuffSlab;
            for (int i = 26816; i <= 26895; i++)
                materials[i] = Material.TuffStairs;
            for (int i = 26896; i <= 27219; i++)
                materials[i] = Material.TuffWall;
            materials[27220] = Material.PolishedTuff;
            for (int i = 27221; i <= 27226; i++)
                materials[i] = Material.PolishedTuffSlab;
            for (int i = 27227; i <= 27306; i++)
                materials[i] = Material.PolishedTuffStairs;
            for (int i = 27307; i <= 27630; i++)
                materials[i] = Material.PolishedTuffWall;
            materials[27631] = Material.ChiseledTuff;
            materials[27632] = Material.TuffBricks;
            for (int i = 27633; i <= 27638; i++)
                materials[i] = Material.TuffBrickSlab;
            for (int i = 27639; i <= 27718; i++)
                materials[i] = Material.TuffBrickStairs;
            for (int i = 27719; i <= 28042; i++)
                materials[i] = Material.TuffBrickWall;
            materials[28043] = Material.ChiseledTuffBricks;
            materials[28044] = Material.Sulfur;
            for (int i = 28045; i <= 28049; i++)
                materials[i] = Material.PotentSulfur;
            for (int i = 28050; i <= 28055; i++)
                materials[i] = Material.SulfurSlab;
            for (int i = 28056; i <= 28135; i++)
                materials[i] = Material.SulfurStairs;
            for (int i = 28136; i <= 28459; i++)
                materials[i] = Material.SulfurWall;
            materials[28460] = Material.PolishedSulfur;
            for (int i = 28461; i <= 28466; i++)
                materials[i] = Material.PolishedSulfurSlab;
            for (int i = 28467; i <= 28546; i++)
                materials[i] = Material.PolishedSulfurStairs;
            for (int i = 28547; i <= 28870; i++)
                materials[i] = Material.PolishedSulfurWall;
            materials[28871] = Material.SulfurBricks;
            for (int i = 28872; i <= 28877; i++)
                materials[i] = Material.SulfurBrickSlab;
            for (int i = 28878; i <= 28957; i++)
                materials[i] = Material.SulfurBrickStairs;
            for (int i = 28958; i <= 29281; i++)
                materials[i] = Material.SulfurBrickWall;
            materials[29282] = Material.ChiseledSulfur;
            materials[29283] = Material.Cinnabar;
            for (int i = 29284; i <= 29289; i++)
                materials[i] = Material.CinnabarSlab;
            for (int i = 29290; i <= 29369; i++)
                materials[i] = Material.CinnabarStairs;
            for (int i = 29370; i <= 29693; i++)
                materials[i] = Material.CinnabarWall;
            materials[29694] = Material.PolishedCinnabar;
            for (int i = 29695; i <= 29700; i++)
                materials[i] = Material.PolishedCinnabarSlab;
            for (int i = 29701; i <= 29780; i++)
                materials[i] = Material.PolishedCinnabarStairs;
            for (int i = 29781; i <= 30104; i++)
                materials[i] = Material.PolishedCinnabarWall;
            materials[30105] = Material.CinnabarBricks;
            for (int i = 30106; i <= 30111; i++)
                materials[i] = Material.CinnabarBrickSlab;
            for (int i = 30112; i <= 30191; i++)
                materials[i] = Material.CinnabarBrickStairs;
            for (int i = 30192; i <= 30515; i++)
                materials[i] = Material.CinnabarBrickWall;
            materials[30516] = Material.ChiseledCinnabar;
            materials[30517] = Material.Calcite;
            materials[30518] = Material.TintedGlass;
            materials[30519] = Material.PowderSnow;
            for (int i = 30520; i <= 30615; i++)
                materials[i] = Material.SculkSensor;
            for (int i = 30616; i <= 30999; i++)
                materials[i] = Material.CalibratedSculkSensor;
            materials[31000] = Material.Sculk;
            for (int i = 31001; i <= 31128; i++)
                materials[i] = Material.SculkVein;
            for (int i = 31129; i <= 31130; i++)
                materials[i] = Material.SculkCatalyst;
            for (int i = 31131; i <= 31138; i++)
                materials[i] = Material.SculkShrieker;
            materials[31139] = Material.CopperBlock;
            materials[31140] = Material.ExposedCopper;
            materials[31141] = Material.WeatheredCopper;
            materials[31142] = Material.OxidizedCopper;
            materials[31143] = Material.WaxedCopperBlock;
            materials[31144] = Material.WaxedExposedCopper;
            materials[31145] = Material.WaxedWeatheredCopper;
            materials[31146] = Material.WaxedOxidizedCopper;
            materials[31147] = Material.CopperOre;
            materials[31148] = Material.DeepslateCopperOre;
            materials[31149] = Material.CutCopper;
            materials[31150] = Material.ExposedCutCopper;
            materials[31151] = Material.WeatheredCutCopper;
            materials[31152] = Material.OxidizedCutCopper;
            materials[31153] = Material.WaxedCutCopper;
            materials[31154] = Material.WaxedExposedCutCopper;
            materials[31155] = Material.WaxedWeatheredCutCopper;
            materials[31156] = Material.WaxedOxidizedCutCopper;
            materials[31157] = Material.ChiseledCopper;
            materials[31158] = Material.ExposedChiseledCopper;
            materials[31159] = Material.WeatheredChiseledCopper;
            materials[31160] = Material.OxidizedChiseledCopper;
            materials[31161] = Material.WaxedChiseledCopper;
            materials[31162] = Material.WaxedExposedChiseledCopper;
            materials[31163] = Material.WaxedWeatheredChiseledCopper;
            materials[31164] = Material.WaxedOxidizedChiseledCopper;
            for (int i = 31165; i <= 31244; i++)
                materials[i] = Material.CutCopperStairs;
            for (int i = 31245; i <= 31324; i++)
                materials[i] = Material.ExposedCutCopperStairs;
            for (int i = 31325; i <= 31404; i++)
                materials[i] = Material.WeatheredCutCopperStairs;
            for (int i = 31405; i <= 31484; i++)
                materials[i] = Material.OxidizedCutCopperStairs;
            for (int i = 31485; i <= 31564; i++)
                materials[i] = Material.WaxedCutCopperStairs;
            for (int i = 31565; i <= 31644; i++)
                materials[i] = Material.WaxedExposedCutCopperStairs;
            for (int i = 31645; i <= 31724; i++)
                materials[i] = Material.WaxedWeatheredCutCopperStairs;
            for (int i = 31725; i <= 31804; i++)
                materials[i] = Material.WaxedOxidizedCutCopperStairs;
            for (int i = 31805; i <= 31810; i++)
                materials[i] = Material.CutCopperSlab;
            for (int i = 31811; i <= 31816; i++)
                materials[i] = Material.ExposedCutCopperSlab;
            for (int i = 31817; i <= 31822; i++)
                materials[i] = Material.WeatheredCutCopperSlab;
            for (int i = 31823; i <= 31828; i++)
                materials[i] = Material.OxidizedCutCopperSlab;
            for (int i = 31829; i <= 31834; i++)
                materials[i] = Material.WaxedCutCopperSlab;
            for (int i = 31835; i <= 31840; i++)
                materials[i] = Material.WaxedExposedCutCopperSlab;
            for (int i = 31841; i <= 31846; i++)
                materials[i] = Material.WaxedWeatheredCutCopperSlab;
            for (int i = 31847; i <= 31852; i++)
                materials[i] = Material.WaxedOxidizedCutCopperSlab;
            for (int i = 31853; i <= 31916; i++)
                materials[i] = Material.CopperDoor;
            for (int i = 31917; i <= 31980; i++)
                materials[i] = Material.ExposedCopperDoor;
            for (int i = 31981; i <= 32044; i++)
                materials[i] = Material.WeatheredCopperDoor;
            for (int i = 32045; i <= 32108; i++)
                materials[i] = Material.OxidizedCopperDoor;
            for (int i = 32109; i <= 32172; i++)
                materials[i] = Material.WaxedCopperDoor;
            for (int i = 32173; i <= 32236; i++)
                materials[i] = Material.WaxedExposedCopperDoor;
            for (int i = 32237; i <= 32300; i++)
                materials[i] = Material.WaxedWeatheredCopperDoor;
            for (int i = 32301; i <= 32364; i++)
                materials[i] = Material.WaxedOxidizedCopperDoor;
            for (int i = 32365; i <= 32428; i++)
                materials[i] = Material.CopperTrapdoor;
            for (int i = 32429; i <= 32492; i++)
                materials[i] = Material.ExposedCopperTrapdoor;
            for (int i = 32493; i <= 32556; i++)
                materials[i] = Material.WeatheredCopperTrapdoor;
            for (int i = 32557; i <= 32620; i++)
                materials[i] = Material.OxidizedCopperTrapdoor;
            for (int i = 32621; i <= 32684; i++)
                materials[i] = Material.WaxedCopperTrapdoor;
            for (int i = 32685; i <= 32748; i++)
                materials[i] = Material.WaxedExposedCopperTrapdoor;
            for (int i = 32749; i <= 32812; i++)
                materials[i] = Material.WaxedWeatheredCopperTrapdoor;
            for (int i = 32813; i <= 32876; i++)
                materials[i] = Material.WaxedOxidizedCopperTrapdoor;
            for (int i = 32877; i <= 32878; i++)
                materials[i] = Material.CopperGrate;
            for (int i = 32879; i <= 32880; i++)
                materials[i] = Material.ExposedCopperGrate;
            for (int i = 32881; i <= 32882; i++)
                materials[i] = Material.WeatheredCopperGrate;
            for (int i = 32883; i <= 32884; i++)
                materials[i] = Material.OxidizedCopperGrate;
            for (int i = 32885; i <= 32886; i++)
                materials[i] = Material.WaxedCopperGrate;
            for (int i = 32887; i <= 32888; i++)
                materials[i] = Material.WaxedExposedCopperGrate;
            for (int i = 32889; i <= 32890; i++)
                materials[i] = Material.WaxedWeatheredCopperGrate;
            for (int i = 32891; i <= 32892; i++)
                materials[i] = Material.WaxedOxidizedCopperGrate;
            for (int i = 32893; i <= 32896; i++)
                materials[i] = Material.CopperBulb;
            for (int i = 32897; i <= 32900; i++)
                materials[i] = Material.ExposedCopperBulb;
            for (int i = 32901; i <= 32904; i++)
                materials[i] = Material.WeatheredCopperBulb;
            for (int i = 32905; i <= 32908; i++)
                materials[i] = Material.OxidizedCopperBulb;
            for (int i = 32909; i <= 32912; i++)
                materials[i] = Material.WaxedCopperBulb;
            for (int i = 32913; i <= 32916; i++)
                materials[i] = Material.WaxedExposedCopperBulb;
            for (int i = 32917; i <= 32920; i++)
                materials[i] = Material.WaxedWeatheredCopperBulb;
            for (int i = 32921; i <= 32924; i++)
                materials[i] = Material.WaxedOxidizedCopperBulb;
            for (int i = 32925; i <= 32948; i++)
                materials[i] = Material.CopperChest;
            for (int i = 32949; i <= 32972; i++)
                materials[i] = Material.ExposedCopperChest;
            for (int i = 32973; i <= 32996; i++)
                materials[i] = Material.WeatheredCopperChest;
            for (int i = 32997; i <= 33020; i++)
                materials[i] = Material.OxidizedCopperChest;
            for (int i = 33021; i <= 33044; i++)
                materials[i] = Material.WaxedCopperChest;
            for (int i = 33045; i <= 33068; i++)
                materials[i] = Material.WaxedExposedCopperChest;
            for (int i = 33069; i <= 33092; i++)
                materials[i] = Material.WaxedWeatheredCopperChest;
            for (int i = 33093; i <= 33116; i++)
                materials[i] = Material.WaxedOxidizedCopperChest;
            for (int i = 33117; i <= 33148; i++)
                materials[i] = Material.CopperGolemStatue;
            for (int i = 33149; i <= 33180; i++)
                materials[i] = Material.ExposedCopperGolemStatue;
            for (int i = 33181; i <= 33212; i++)
                materials[i] = Material.WeatheredCopperGolemStatue;
            for (int i = 33213; i <= 33244; i++)
                materials[i] = Material.OxidizedCopperGolemStatue;
            for (int i = 33245; i <= 33276; i++)
                materials[i] = Material.WaxedCopperGolemStatue;
            for (int i = 33277; i <= 33308; i++)
                materials[i] = Material.WaxedExposedCopperGolemStatue;
            for (int i = 33309; i <= 33340; i++)
                materials[i] = Material.WaxedWeatheredCopperGolemStatue;
            for (int i = 33341; i <= 33372; i++)
                materials[i] = Material.WaxedOxidizedCopperGolemStatue;
            for (int i = 33373; i <= 33396; i++)
                materials[i] = Material.LightningRod;
            for (int i = 33397; i <= 33420; i++)
                materials[i] = Material.ExposedLightningRod;
            for (int i = 33421; i <= 33444; i++)
                materials[i] = Material.WeatheredLightningRod;
            for (int i = 33445; i <= 33468; i++)
                materials[i] = Material.OxidizedLightningRod;
            for (int i = 33469; i <= 33492; i++)
                materials[i] = Material.WaxedLightningRod;
            for (int i = 33493; i <= 33516; i++)
                materials[i] = Material.WaxedExposedLightningRod;
            for (int i = 33517; i <= 33540; i++)
                materials[i] = Material.WaxedWeatheredLightningRod;
            for (int i = 33541; i <= 33564; i++)
                materials[i] = Material.WaxedOxidizedLightningRod;
            materials[33565] = Material.DripstoneBlock;
            for (int i = 33566; i <= 33585; i++)
                materials[i] = Material.PointedDripstone;
            for (int i = 33586; i <= 33605; i++)
                materials[i] = Material.SulfurSpike;
            for (int i = 33606; i <= 33657; i++)
                materials[i] = Material.CaveVines;
            for (int i = 33658; i <= 33659; i++)
                materials[i] = Material.CaveVinesPlant;
            materials[33660] = Material.SporeBlossom;
            materials[33661] = Material.Azalea;
            materials[33662] = Material.FloweringAzalea;
            materials[33663] = Material.MossCarpet;
            for (int i = 33664; i <= 33679; i++)
                materials[i] = Material.PinkPetals;
            for (int i = 33680; i <= 33695; i++)
                materials[i] = Material.Wildflowers;
            for (int i = 33696; i <= 33711; i++)
                materials[i] = Material.LeafLitter;
            materials[33712] = Material.MossBlock;
            for (int i = 33713; i <= 33744; i++)
                materials[i] = Material.BigDripleaf;
            for (int i = 33745; i <= 33752; i++)
                materials[i] = Material.BigDripleafStem;
            for (int i = 33753; i <= 33768; i++)
                materials[i] = Material.SmallDripleaf;
            for (int i = 33769; i <= 33770; i++)
                materials[i] = Material.HangingRoots;
            materials[33771] = Material.RootedDirt;
            materials[33772] = Material.Mud;
            for (int i = 33773; i <= 33775; i++)
                materials[i] = Material.Deepslate;
            materials[33776] = Material.CobbledDeepslate;
            for (int i = 33777; i <= 33856; i++)
                materials[i] = Material.CobbledDeepslateStairs;
            for (int i = 33857; i <= 33862; i++)
                materials[i] = Material.CobbledDeepslateSlab;
            for (int i = 33863; i <= 34186; i++)
                materials[i] = Material.CobbledDeepslateWall;
            materials[34187] = Material.PolishedDeepslate;
            for (int i = 34188; i <= 34267; i++)
                materials[i] = Material.PolishedDeepslateStairs;
            for (int i = 34268; i <= 34273; i++)
                materials[i] = Material.PolishedDeepslateSlab;
            for (int i = 34274; i <= 34597; i++)
                materials[i] = Material.PolishedDeepslateWall;
            materials[34598] = Material.DeepslateTiles;
            for (int i = 34599; i <= 34678; i++)
                materials[i] = Material.DeepslateTileStairs;
            for (int i = 34679; i <= 34684; i++)
                materials[i] = Material.DeepslateTileSlab;
            for (int i = 34685; i <= 35008; i++)
                materials[i] = Material.DeepslateTileWall;
            materials[35009] = Material.DeepslateBricks;
            for (int i = 35010; i <= 35089; i++)
                materials[i] = Material.DeepslateBrickStairs;
            for (int i = 35090; i <= 35095; i++)
                materials[i] = Material.DeepslateBrickSlab;
            for (int i = 35096; i <= 35419; i++)
                materials[i] = Material.DeepslateBrickWall;
            materials[35420] = Material.ChiseledDeepslate;
            materials[35421] = Material.CrackedDeepslateBricks;
            materials[35422] = Material.CrackedDeepslateTiles;
            for (int i = 35423; i <= 35425; i++)
                materials[i] = Material.InfestedDeepslate;
            materials[35426] = Material.SmoothBasalt;
            materials[35427] = Material.RawIronBlock;
            materials[35428] = Material.RawCopperBlock;
            materials[35429] = Material.RawGoldBlock;
            materials[35430] = Material.PottedAzaleaBush;
            materials[35431] = Material.PottedFloweringAzaleaBush;
            for (int i = 35432; i <= 35434; i++)
                materials[i] = Material.OchreFroglight;
            for (int i = 35435; i <= 35437; i++)
                materials[i] = Material.VerdantFroglight;
            for (int i = 35438; i <= 35440; i++)
                materials[i] = Material.PearlescentFroglight;
            materials[35441] = Material.Frogspawn;
            materials[35442] = Material.ReinforcedDeepslate;
            for (int i = 35443; i <= 35458; i++)
                materials[i] = Material.DecoratedPot;
            for (int i = 35459; i <= 35506; i++)
                materials[i] = Material.Crafter;
            for (int i = 35507; i <= 35518; i++)
                materials[i] = Material.TrialSpawner;
            for (int i = 35519; i <= 35550; i++)
                materials[i] = Material.Vault;
            for (int i = 35551; i <= 35552; i++)
                materials[i] = Material.HeavyCore;
            materials[35553] = Material.PaleMossBlock;
            for (int i = 35554; i <= 35715; i++)
                materials[i] = Material.PaleMossCarpet;
            for (int i = 35716; i <= 35717; i++)
                materials[i] = Material.PaleHangingMoss;
            materials[35718] = Material.OpenEyeblossom;
            materials[35719] = Material.ClosedEyeblossom;
            materials[35720] = Material.PottedOpenEyeblossom;
            materials[35721] = Material.PottedClosedEyeblossom;
            materials[35722] = Material.FireflyBush;
        }

        // <auto-generated block-state-properties>
        private static readonly BlockStateDefinition[] stateDefinitions =
        [
            new(8, 2,
            [
                new("snowy", ["true", "false"], 1)
            ]),
            new(12, 2,
            [
                new("snowy", ["true", "false"], 1)
            ]),
            new(22, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(30, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(32, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(34, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(36, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(38, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(40, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(42, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(44, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(46, 40,
            [
                new("age", ["0", "1", "2", "3", "4"], 8),
                new("hanging", ["true", "false"], 4),
                new("stage", ["0", "1"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(86, 2,
            [
                new("stage", ["0", "1"], 1)
            ]),
            new(89, 16,
            [
                new("level", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(105, 16,
            [
                new("level", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(122, 4,
            [
                new("dusted", ["0", "1", "2", "3"], 1)
            ]),
            new(128, 4,
            [
                new("dusted", ["0", "1", "2", "3"], 1)
            ]),
            new(139, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(142, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(145, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(148, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(151, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(154, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(157, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(160, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(163, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(166, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(169, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(171, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(174, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(177, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(180, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(183, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(186, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(189, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(192, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(195, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(198, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(201, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(204, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(207, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(210, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(213, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(216, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(219, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(222, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(225, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(228, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(231, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(234, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(237, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(240, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(243, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(246, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(249, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(252, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(255, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(258, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(261, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(264, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(267, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(295, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(323, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(351, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(379, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(407, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(435, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(463, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(491, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(519, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(547, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(575, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(603, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(631, 28,
            [
                new("distance", ["1", "2", "3", "4", "5", "6", "7"], 4),
                new("persistent", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(665, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("triggered", ["true", "false"], 1)
            ]),
            new(680, 1350,
            [
                new("instrument", ["harp", "basedrum", "snare", "hat", "bass", "flute", "bell", "guitar", "chime", "xylophone", "iron_xylophone", "cow_bell", "didgeridoo", "bit", "banjo", "pling", "trumpet", "trumpet_exposed", "trumpet_oxidized", "trumpet_weathered", "zombie", "skeleton", "creeper", "dragon", "wither_skeleton", "piglin", "custom_head"], 50),
                new("note", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(2030, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2046, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2062, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2078, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2094, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2110, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2126, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2142, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2158, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2174, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2190, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2206, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2222, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2238, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2254, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2270, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2286, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("occupied", ["true", "false"], 2),
                new("part", ["head", "foot"], 1)
            ]),
            new(2302, 24,
            [
                new("powered", ["true", "false"], 12),
                new("shape", ["north_south", "east_west", "ascending_east", "ascending_west", "ascending_north", "ascending_south"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2326, 24,
            [
                new("powered", ["true", "false"], 12),
                new("shape", ["north_south", "east_west", "ascending_east", "ascending_west", "ascending_north", "ascending_south"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2350, 12,
            [
                new("extended", ["true", "false"], 6),
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(2371, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(2373, 12,
            [
                new("extended", ["true", "false"], 6),
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(2385, 24,
            [
                new("type", ["normal", "sticky"], 1),
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("short", ["true", "false"], 2)
            ]),
            new(2425, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2505, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2585, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2665, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2745, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2825, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2905, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(2985, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3065, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3145, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3225, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3305, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3385, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3465, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3545, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3625, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3705, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3711, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3717, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3723, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3729, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3735, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3741, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3747, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3753, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3759, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3765, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3771, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3777, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3783, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3789, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3795, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(3801, 12,
            [
                new("type", ["normal", "sticky"], 1),
                new("facing", ["north", "east", "south", "west", "up", "down"], 2)
            ]),
            new(3833, 2,
            [
                new("unstable", ["true", "false"], 1)
            ]),
            new(3836, 256,
            [
                new("facing", ["north", "south", "west", "east"], 64),
                new("slot_0_occupied", ["true", "false"], 32),
                new("slot_1_occupied", ["true", "false"], 16),
                new("slot_2_occupied", ["true", "false"], 8),
                new("slot_3_occupied", ["true", "false"], 4),
                new("slot_4_occupied", ["true", "false"], 2),
                new("slot_5_occupied", ["true", "false"], 1)
            ]),
            new(4092, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4156, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4220, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4284, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4348, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4412, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4476, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4540, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4604, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4668, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4732, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4796, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4860, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("powered", ["true", "false"], 8),
                new("side_chain", ["unconnected", "right", "center", "left"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(4927, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(4931, 512,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(5445, 18,
            [
                new("axis", ["x", "y", "z"], 6),
                new("creaking_heart_state", ["uprooted", "dormant", "awake"], 2),
                new("natural", ["true", "false"], 1)
            ]),
            new(5463, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(5543, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(5567, 1296,
            [
                new("east", ["up", "side", "none"], 432),
                new("north", ["up", "side", "none"], 144),
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 9),
                new("south", ["up", "side", "none"], 3),
                new("west", ["up", "side", "none"], 1)
            ]),
            new(6867, 8,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(6875, 8,
            [
                new("moisture", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(6883, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("lit", ["true", "false"], 1)
            ]),
            new(6891, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(6923, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(6955, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(6987, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7019, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7051, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7083, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7115, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7147, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7179, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7211, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7243, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(7307, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7315, 20,
            [
                new("shape", ["north_south", "east_west", "ascending_east", "ascending_west", "ascending_north", "ascending_south", "south_east", "south_west", "north_west", "north_east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7335, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7415, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7423, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7431, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7439, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7447, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7455, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7463, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7471, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7479, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7487, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7495, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7503, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7567, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7631, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7695, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7759, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7823, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7887, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(7951, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8015, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8079, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8143, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8207, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8271, 64,
            [
                new("attached", ["true", "false"], 32),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8335, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8343, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8351, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8359, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8367, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8375, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8383, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8391, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8399, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8407, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8415, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8423, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8431, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8439, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(8463, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8465, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(8529, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8531, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8533, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8535, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8537, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8539, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8541, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8543, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8545, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8547, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8549, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(8551, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(8553, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(8555, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(8557, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("lit", ["true", "false"], 1)
            ]),
            new(8565, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(8589, 8,
            [
                new("layers", ["1", "2", "3", "4", "5", "6", "7", "8"], 1)
            ]),
            new(8599, 16,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(8617, 16,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(8633, 2,
            [
                new("has_record", ["true", "false"], 1)
            ]),
            new(8635, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(8670, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(8673, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(8677, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(8682, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(8687, 2,
            [
                new("axis", ["x", "z"], 1)
            ]),
            new(8689, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(8693, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(8697, 7,
            [
                new("bites", ["0", "1", "2", "3", "4", "5", "6"], 1)
            ]),
            new(8704, 64,
            [
                new("delay", ["1", "2", "3", "4"], 16),
                new("facing", ["north", "south", "west", "east"], 4),
                new("locked", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(8784, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8848, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8912, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(8976, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9040, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9104, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9168, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9232, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9296, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9360, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9424, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9500, 64,
            [
                new("down", ["true", "false"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9564, 64,
            [
                new("down", ["true", "false"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9628, 64,
            [
                new("down", ["true", "false"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9692, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9724, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9756, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9788, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9820, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9852, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9884, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9916, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9948, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(9980, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9986, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9992, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(9998, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10004, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10010, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10016, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10022, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10028, 6,
            [
                new("axis", ["x", "y", "z"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10034, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(10068, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(10072, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(10076, 8,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(10084, 8,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(10092, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(10124, 128,
            [
                new("down", ["true", "false"], 64),
                new("east", ["true", "false"], 32),
                new("north", ["true", "false"], 16),
                new("south", ["true", "false"], 8),
                new("up", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(10252, 128,
            [
                new("down", ["true", "false"], 64),
                new("east", ["true", "false"], 32),
                new("north", ["true", "false"], 16),
                new("south", ["true", "false"], 8),
                new("up", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(10380, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(10412, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10492, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10572, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10652, 2,
            [
                new("snowy", ["true", "false"], 1)
            ]),
            new(10657, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10737, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(10743, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(11069, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(11101, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11181, 4,
            [
                new("age", ["0", "1", "2", "3"], 1)
            ]),
            new(11186, 8,
            [
                new("has_bottle_0", ["true", "false"], 4),
                new("has_bottle_1", ["true", "false"], 2),
                new("has_bottle_2", ["true", "false"], 1)
            ]),
            new(11195, 3,
            [
                new("level", ["1", "2", "3"], 1)
            ]),
            new(11199, 3,
            [
                new("level", ["1", "2", "3"], 1)
            ]),
            new(11203, 8,
            [
                new("eye", ["true", "false"], 4),
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(11213, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(11215, 12,
            [
                new("age", ["0", "1", "2"], 4),
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(11227, 8,
            [
                new("age", ["0", "1"], 4),
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(11235, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11317, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11325, 16,
            [
                new("attached", ["true", "false"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(11341, 128,
            [
                new("attached", ["true", "false"], 64),
                new("disarmed", ["true", "false"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("powered", ["true", "false"], 4),
                new("south", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(11470, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11550, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11630, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(11710, 12,
            [
                new("conditional", ["true", "false"], 6),
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(11723, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(12047, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(12402, 8,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(12410, 8,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7"], 1)
            ]),
            new(12418, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12442, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12466, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12490, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12514, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12538, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12562, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12586, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12610, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12634, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12658, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12682, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12714, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12722, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12754, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12762, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12794, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12802, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12834, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12842, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12874, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12882, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12914, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12922, 32,
            [
                new("powered", ["true", "false"], 16),
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(12954, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(12962, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(12966, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(12970, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(12974, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(12998, 16,
            [
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(13014, 16,
            [
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(13030, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("mode", ["compare", "subtract"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(13046, 32,
            [
                new("inverted", ["true", "false"], 16),
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(13080, 10,
            [
                new("enabled", ["true", "false"], 5),
                new("facing", ["down", "north", "south", "west", "east"], 1)
            ]),
            new(13092, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(13095, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(13175, 24,
            [
                new("powered", ["true", "false"], 12),
                new("shape", ["north_south", "east_west", "ascending_east", "ascending_west", "ascending_north", "ascending_south"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(13199, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("triggered", ["true", "false"], 1)
            ]),
            new(13227, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13259, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13291, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13323, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13355, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13387, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13419, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13451, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13483, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13515, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13547, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13579, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13611, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13643, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13675, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13707, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(13739, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(13819, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(13899, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(13979, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14059, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14139, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14219, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14299, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14380, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14382, 32,
            [
                new("level", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14414, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14481, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14561, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14641, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14721, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14727, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14733, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(14740, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(14762, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14764, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14766, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14768, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14770, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14772, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(14774, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14790, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14806, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14822, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14838, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14854, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14870, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14886, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14902, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14918, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14934, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14950, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14966, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14982, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(14998, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(15014, 16,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(15030, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15034, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15038, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15042, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15046, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15050, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15054, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15058, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15062, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15066, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15070, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15074, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15078, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15082, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15086, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15090, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(15097, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15177, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15183, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15189, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15195, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15201, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15207, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15213, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15219, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15225, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15231, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15237, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15243, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15249, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15255, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15261, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15267, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15273, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15279, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15285, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15291, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15297, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15303, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15309, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15315, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15322, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(15331, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15363, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15395, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15427, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15459, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15491, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15523, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15555, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15587, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15619, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(15651, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15683, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15715, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15747, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15779, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15811, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15843, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15875, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15907, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15939, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(15971, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16035, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16099, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16163, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16227, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16291, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16355, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16419, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16483, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16547, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16611, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16617, 64,
            [
                new("down", ["true", "false"], 32),
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("up", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(16681, 6,
            [
                new("age", ["0", "1", "2", "3", "4", "5"], 1)
            ]),
            new(16688, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(16694, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(16697, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(16778, 2,
            [
                new("age", ["0", "1"], 1)
            ]),
            new(16780, 10,
            [
                new("age", ["0", "1", "2", "3", "4"], 2),
                new("half", ["upper", "lower"], 1)
            ]),
            new(16790, 2,
            [
                new("half", ["upper", "lower"], 1)
            ]),
            new(16792, 4,
            [
                new("age", ["0", "1", "2", "3"], 1)
            ]),
            new(16798, 12,
            [
                new("conditional", ["true", "false"], 6),
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16810, 12,
            [
                new("conditional", ["true", "false"], 6),
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16822, 4,
            [
                new("age", ["0", "1", "2", "3"], 1)
            ]),
            new(16829, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(16833, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(16845, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16851, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16857, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16863, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16869, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16875, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16881, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16887, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16893, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16899, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16905, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16911, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16917, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16923, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16929, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16935, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16941, 6,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 1)
            ]),
            new(16947, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16951, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16955, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16959, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16963, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16967, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16971, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16975, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16979, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16983, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16987, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16991, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16995, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(16999, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(17003, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(17007, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(17027, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17107, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17187, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17267, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17347, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17427, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17507, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17587, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17667, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17747, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17827, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17907, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(17987, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18067, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18147, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18227, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18307, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18313, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18319, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18325, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18331, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18337, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18343, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18349, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18355, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18361, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18367, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18373, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18379, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18385, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18391, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18397, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18419, 26,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25"], 1)
            ]),
            new(18447, 12,
            [
                new("eggs", ["1", "2", "3", "4"], 3),
                new("hatch", ["0", "1", "2"], 1)
            ]),
            new(18459, 3,
            [
                new("hatch", ["0", "1", "2"], 1)
            ]),
            new(18462, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("hydration", ["0", "1", "2", "3"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18504, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18506, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18508, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18510, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18512, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18514, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18516, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18518, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18520, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18522, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18524, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18526, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18528, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18530, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18532, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18534, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18536, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18538, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18540, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18542, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18544, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18552, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18560, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18568, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18576, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18584, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18592, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18600, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18608, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18616, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18624, 8,
            [
                new("pickles", ["1", "2", "3", "4"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18633, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18636, 12,
            [
                new("age", ["0", "1"], 6),
                new("leaves", ["none", "small", "large"], 2),
                new("stage", ["0", "1"], 1)
            ]),
            new(18651, 2,
            [
                new("drag", ["true", "false"], 1)
            ]),
            new(18653, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18733, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18813, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18893, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(18973, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19053, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19133, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19213, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19293, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19373, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19453, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19533, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19613, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19693, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19773, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19779, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19785, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19791, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19797, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19803, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19809, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19815, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19821, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19827, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19833, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19839, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19845, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(19851, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(20175, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(20499, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(20823, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(21147, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(21471, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(21795, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(22119, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(22443, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(22767, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(23091, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(23415, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(23739, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(24063, 32,
            [
                new("bottom", ["true", "false"], 16),
                new("distance", ["0", "1", "2", "3", "4", "5", "6", "7"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24095, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(24099, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("open", ["true", "false"], 1)
            ]),
            new(24111, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("lit", ["true", "false"], 1)
            ]),
            new(24119, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("lit", ["true", "false"], 1)
            ]),
            new(24129, 12,
            [
                new("face", ["floor", "wall", "ceiling"], 4),
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(24141, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("has_book", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24158, 4,
            [
                new("facing", ["north", "south", "west", "east"], 1)
            ]),
            new(24162, 32,
            [
                new("attachment", ["floor", "ceiling", "single_wall", "double_wall"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24194, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24198, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24202, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24206, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24210, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24214, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24218, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24222, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24226, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24230, 4,
            [
                new("hanging", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24234, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("lit", ["true", "false"], 4),
                new("signal_fire", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24266, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("lit", ["true", "false"], 4),
                new("signal_fire", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24298, 4,
            [
                new("age", ["0", "1", "2", "3"], 1)
            ]),
            new(24302, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24305, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24308, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24311, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24319, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24322, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24325, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24328, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(24334, 26,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25"], 1)
            ]),
            new(24361, 26,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25"], 1)
            ]),
            new(24391, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24397, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24403, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(24405, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(24407, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(24439, 32,
            [
                new("east", ["true", "false"], 16),
                new("north", ["true", "false"], 8),
                new("south", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(24471, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24535, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24599, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24631, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("in_wall", ["true", "false"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24663, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24743, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(24823, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24847, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24871, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24935, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(24999, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25031, 32,
            [
                new("rotation", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25063, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25071, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25079, 4,
            [
                new("mode", ["save", "load", "corner", "data"], 1)
            ]),
            new(25083, 12,
            [
                new("orientation", ["down_east", "down_north", "down_south", "down_west", "up_east", "up_north", "up_south", "up_west", "west_up", "east_up", "north_up", "south_up"], 1)
            ]),
            new(25095, 4,
            [
                new("mode", ["start", "log", "fail", "accept"], 1)
            ]),
            new(25100, 9,
            [
                new("level", ["0", "1", "2", "3", "4", "5", "6", "7", "8"], 1)
            ]),
            new(25109, 16,
            [
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 1)
            ]),
            new(25125, 24,
            [
                new("facing", ["north", "south", "west", "east"], 6),
                new("honey_level", ["0", "1", "2", "3", "4", "5"], 1)
            ]),
            new(25149, 24,
            [
                new("facing", ["north", "south", "west", "east"], 6),
                new("honey_level", ["0", "1", "2", "3", "4", "5"], 1)
            ]),
            new(25178, 5,
            [
                new("charges", ["0", "1", "2", "3", "4"], 1)
            ]),
            new(25189, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25269, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(25593, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25603, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25609, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(25689, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(26014, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26094, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26100, 2,
            [
                new("powered", ["true", "false"], 1)
            ]),
            new(26102, 24,
            [
                new("face", ["floor", "wall", "ceiling"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(26126, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(26453, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26469, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26485, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26501, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26517, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26533, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26549, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26565, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26581, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26597, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26613, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26629, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26645, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26661, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26677, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26693, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26709, 16,
            [
                new("candles", ["1", "2", "3", "4"], 4),
                new("lit", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26725, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26727, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26729, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26731, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26733, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26735, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26737, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26739, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26741, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26743, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26745, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26747, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26749, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26751, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26753, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26755, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26757, 2,
            [
                new("lit", ["true", "false"], 1)
            ]),
            new(26761, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26773, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26785, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26797, 12,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26810, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26816, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(26896, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(27221, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(27227, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(27307, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(27633, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(27639, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(27719, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(28045, 5,
            [
                new("potent_sulfur_state", ["dry", "wet", "dormant", "erupting", "continuous"], 1)
            ]),
            new(28050, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28056, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28136, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(28461, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28467, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28547, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(28872, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28878, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(28958, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(29284, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(29290, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(29370, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(29695, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(29701, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(29781, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(30106, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(30112, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(30192, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(30520, 96,
            [
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 6),
                new("sculk_sensor_phase", ["inactive", "active", "cooldown"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(30616, 384,
            [
                new("facing", ["north", "south", "west", "east"], 96),
                new("power", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"], 6),
                new("sculk_sensor_phase", ["inactive", "active", "cooldown"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31001, 128,
            [
                new("down", ["true", "false"], 64),
                new("east", ["true", "false"], 32),
                new("north", ["true", "false"], 16),
                new("south", ["true", "false"], 8),
                new("up", ["true", "false"], 4),
                new("waterlogged", ["true", "false"], 2),
                new("west", ["true", "false"], 1)
            ]),
            new(31129, 2,
            [
                new("bloom", ["true", "false"], 1)
            ]),
            new(31131, 8,
            [
                new("can_summon", ["true", "false"], 4),
                new("shrieking", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31165, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31245, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31325, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31405, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31485, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31565, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31645, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31725, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31805, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31811, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31817, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31823, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31829, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31835, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31841, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31847, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(31853, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(31917, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(31981, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32045, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32109, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32173, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32237, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32301, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["upper", "lower"], 8),
                new("hinge", ["left", "right"], 4),
                new("open", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32365, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32429, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32493, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32557, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32621, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32685, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32749, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32813, 64,
            [
                new("facing", ["north", "south", "west", "east"], 16),
                new("half", ["top", "bottom"], 8),
                new("open", ["true", "false"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32877, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32879, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32881, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32883, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32885, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32887, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32889, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32891, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32893, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32897, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32901, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32905, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32909, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32913, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32917, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32921, 4,
            [
                new("lit", ["true", "false"], 2),
                new("powered", ["true", "false"], 1)
            ]),
            new(32925, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32949, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32973, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(32997, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33021, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33045, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33069, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33093, 24,
            [
                new("type", ["single", "left", "right"], 2),
                new("facing", ["north", "south", "west", "east"], 6),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33117, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33149, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33181, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33213, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33245, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33277, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33309, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33341, 32,
            [
                new("copper_golem_pose", ["standing", "sitting", "running", "star"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33373, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33397, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33421, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33445, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33469, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33493, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33517, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33541, 24,
            [
                new("facing", ["north", "east", "south", "west", "up", "down"], 4),
                new("powered", ["true", "false"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33566, 20,
            [
                new("thickness", ["tip_merge", "tip", "frustum", "middle", "base"], 4),
                new("vertical_direction", ["up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33586, 20,
            [
                new("thickness", ["tip_merge", "tip", "frustum", "middle", "base"], 4),
                new("vertical_direction", ["up", "down"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33606, 52,
            [
                new("age", ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25"], 2),
                new("berries", ["true", "false"], 1)
            ]),
            new(33658, 2,
            [
                new("berries", ["true", "false"], 1)
            ]),
            new(33664, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("flower_amount", ["1", "2", "3", "4"], 1)
            ]),
            new(33680, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("flower_amount", ["1", "2", "3", "4"], 1)
            ]),
            new(33696, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("segment_amount", ["1", "2", "3", "4"], 1)
            ]),
            new(33713, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("tilt", ["none", "unstable", "partial", "full"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33745, 8,
            [
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33753, 16,
            [
                new("facing", ["north", "south", "west", "east"], 4),
                new("half", ["upper", "lower"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33769, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33773, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(33777, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33857, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(33863, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(34188, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(34268, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(34274, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(34599, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(34679, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(34685, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(35010, 80,
            [
                new("facing", ["north", "south", "west", "east"], 20),
                new("half", ["top", "bottom"], 10),
                new("shape", ["straight", "inner_left", "inner_right", "outer_left", "outer_right"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(35090, 6,
            [
                new("type", ["top", "bottom", "double"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(35096, 324,
            [
                new("east", ["none", "low", "tall"], 108),
                new("north", ["none", "low", "tall"], 36),
                new("south", ["none", "low", "tall"], 12),
                new("up", ["true", "false"], 6),
                new("waterlogged", ["true", "false"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(35423, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(35432, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(35435, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(35438, 3,
            [
                new("axis", ["x", "y", "z"], 1)
            ]),
            new(35443, 16,
            [
                new("cracked", ["true", "false"], 8),
                new("facing", ["north", "south", "west", "east"], 2),
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(35459, 48,
            [
                new("crafting", ["true", "false"], 24),
                new("orientation", ["down_east", "down_north", "down_south", "down_west", "up_east", "up_north", "up_south", "up_west", "west_up", "east_up", "north_up", "south_up"], 2),
                new("triggered", ["true", "false"], 1)
            ]),
            new(35507, 12,
            [
                new("ominous", ["true", "false"], 6),
                new("trial_spawner_state", ["inactive", "waiting_for_players", "active", "waiting_for_reward_ejection", "ejecting_reward", "cooldown"], 1)
            ]),
            new(35519, 32,
            [
                new("facing", ["north", "south", "west", "east"], 8),
                new("ominous", ["true", "false"], 4),
                new("vault_state", ["inactive", "active", "unlocking", "ejecting"], 1)
            ]),
            new(35551, 2,
            [
                new("waterlogged", ["true", "false"], 1)
            ]),
            new(35554, 162,
            [
                new("bottom", ["true", "false"], 81),
                new("east", ["none", "low", "tall"], 27),
                new("north", ["none", "low", "tall"], 9),
                new("south", ["none", "low", "tall"], 3),
                new("west", ["none", "low", "tall"], 1)
            ]),
            new(35716, 2,
            [
                new("tip", ["true", "false"], 1)
            ]),
        ];
        // </auto-generated block-state-properties>

        protected override Dictionary<int, Material> GetDict() => materials;

        protected override BlockStateDefinition[] GetStateDefinitions()
        {
            return stateDefinitions;
        }
    }
}
