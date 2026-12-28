-- Vice City Real Badges 2.6 | Multi-Port Edition | Viztay
-- Script and numeric label table under GPL-3.0. See CREDITS.txt.
-- Hide shared make labels only after the individual names have been accepted.
-- Use the installer to select a profile. Edited scripts are treated as custom files.
local hideShared = true
local labels = {
    -- 167 primary model labels. The 1995 Rams have one shared label.
    {0x8777EE43, "Chevrolet Sonic"}, -- akane
    {0xFDAEBF27, "Expedition"}, -- aleutian
    {0xE8EE6CE3, "RAV4"}, -- allander
    {0x2D6D913B, "Panigale V2"}, -- alvinov1
    {0x45D56ADA, "Chevrolet Ambulance"}, -- ambulance
    {0xB98738F8, "Audi RS 7"}, -- animus
    {0x32F45821, "'93 Mark VIII"}, -- arcturus
    {0xD3D366B1, "Camry"}, -- asterope2
    {0x258C9364, "Cayenne"}, -- astron
    {0x08852855, "Range Rover Sport"}, -- baller2
    {0xCC8A305C, "Range Rover"}, -- baller8
    {0xC1E908D2, "Dodge Viper SRT"}, -- banshee
    {0x44546439, "'73 Volkswagen Baja Bug"}, -- bfinjection4
    {0xFEFD644F, "Dodge Ram"}, -- bison
    {0x17B17BF8, "Dodge Ram 1500"}, -- bison1800
    {0x50A8BEE2, "Dodge Ram 3500"}, -- bison3800
    {0xAB092C04, "'95 Dodge Ram"}, -- bison4
    {0x194C4397, "Polaris Ranger"}, -- blast
    {0xE5BA6858, "Yamaha Raptor 700"}, -- blazer4
    {0x3DEE5EDA, "'85 CRX"}, -- blista2
    {0x3FC5D440, "'84 Chevrolet Silverado"}, -- bobcatxl
    {0xFF2CD77B, "Dodge Stratus"}, -- bogan
    {0xD756460C, "'65 Buick Riviera"}, -- buccaneer
    {0xEDD516C6, "'07 Dodge Charger"}, -- buffalo
    {0x36F2D2CF, "'19 Dodge Charger Hellcat"}, -- buffalo6
    {0xAFBB2CA4, "'98 Chevrolet Express"}, -- burrito
    {0xF3A5F200, "F-150 Raptor"}, -- caracara4x4
    {0x7B8AB45F, "F12berlinetta"}, -- carbonizzare
    {0x00ABB0C0, "Ducati 1199 Panigale"}, -- carbonrs
    {0xC29F8F4E, "Cadillac Escalade"}, -- cavalcade3
    {0x16186345, "Accord Sport"}, -- chavosxs
    {0x0D4E5F4D, "'95 F512 M"}, -- cheetah2
    {0x14D69010, "'65 Continental"}, -- chino
    {0x17420102, "'72 Harley-Davidson XR750"}, -- cliffhanger
    {0x440851D8, "911"}, -- comet7
    {0xC189E231, "'88 911"}, -- cometretro
    {0x28B67ACA, "Tundra"}, -- contender
    {0x067BC037, "Corvette C7"}, -- coquette
    {0x3C4E2113, "'64 Corvette Sting Ray"}, -- coquette2
    {0x98F65A5E, "Corvette C8"}, -- coquette4
    {0x68A5D1EF, "M2"}, -- cypher
    {0x0443B4F4, "'55 Chevrolet 3100"}, -- declasse500
    {0xFA9D4065, "'59 Cadillac DeVille"}, -- devanity
    {0x4C3FFF49, "'72 AMC Javelin"}, -- deviant
    {0x04CE68AC, "Mustang GT"}, -- dominator
    {0x196F9418, "Mustang GT SN95"}, -- dominator7
    {0xE5B3ACA1, "Mustang GT 5.0"}, -- dominator9
    {0xE0011FC7, "'67 Mustang Buggy"}, -- dominatorbuggy
    {0xE2234987, "'65 Mustang"}, -- dominatorclassic
    {0xD2389392, "Dodge Durango"}, -- dorado
    {0x9C669788, "CBR600RR"}, -- double
    {0x28EAB80F, "Audi S5 Coupe"}, -- drafter
    {0x462FE277, "G 63"}, -- dubsta
    {0x0BBA2261, "'90 Skyline GT-R"}, -- elegy
    {0x4EE74355, "Senna"}, -- emerus
    {0xD7278283, "'85 Cadillac Fleetwood"}, -- emperor
    {0x6882FA73, "'72 XL350"}, -- enduro
    {0x794CB30C, "Scrambler"}, -- esskey
    {0x25676EAF, "R nineT Racer"}, -- fcr
    {0x3A196CEA, "'96 Aristo"}, -- feroci
    {0xE43C11E5, "G35"}, -- fr36
    {0x3944D5A0, "Battista"}, -- furia
    {0x7836CE2F, "'85 Corolla AE86"}, -- futo
    {0xCB84DF29, "'70 Ranchero"}, -- ganado
    {0x734C5E50, "Dodge Challenger Hellcat"}, -- gauntlet4
    {0x817AFAAD, "'70 Dodge Challenger"}, -- gauntlet5
    {0x9628879C, "Chevrolet Suburban"}, -- granger
    {0x1677CBB9, "Chevrolet Suburban LTZ"}, -- granger3600lx
    {0xD7C7B446, "Dodge Durango SRT 392"}, -- gresleyxt
    {0xEDB3AEBD, "Volkswagen Jetta"}, -- greta
    {0x7EAAC5F4, "'92 Buick Skylark"}, -- grouse
    {0x4DC079D7, "718 Cayman"}, -- growler
    {0x70CB15B3, "F-550"}, -- guardiantx2
    {0xEA6A047F, "'95 Patrol"}, -- hellion
    {0x00E83C17, "'50 Mercury Eight"}, -- hermes
    {0x23CA25F2, "'32 Model B"}, -- hustler
    {0xE3788BB1, "'95 Chevrolet Impala SS"}, -- impaler5
    {0xF55D2F7A, "'80 Chevrolet Impala"}, -- impaler6
    {0xAC33179C, "'96 Diablo"}, -- infernus2
    {0x34DD8AA1, "Avalon"}, -- intruder
    {0xBB78956A, "SF90 Stradale"}, -- italirsx
    {0x1B8165D3, "Rolls-Royce Cullinan"}, -- jubilee
    {0xF38C4245, "XE SV Project 8"}, -- jugular
    {0xF8C2E0E7, "Jeep Gladiator"}, -- kamacho
    {0xCE0B9F22, "Navigator"}, -- landstalker2
    {0x2A083060, "'90 Buick Reatta"}, -- lasso
    {0x26321E67, "Streetfighter"}, -- lectro
    {0x57A536C6, "Taurus"}, -- lowline
    {0x63171D46, "'64 Shelby Daytona Coupe"}, -- mambagt
    {0x81634188, "'77 Cadillac Eldorado"}, -- manana
    {0xA5325278, "KTM 500 EXC"}, -- manchez
    {0x49863E9C, "Monster Truck"}, -- marshall
    {0x8A6354B8, "'20 Chevrolet Malibu"}, -- meritlx
    {0x36848602, "Jeep Wrangler"}, -- mesa
    {0xED7EADA4, "Dodge Grand Caravan"}, -- minivan
    {0xE1B7C320, "Explorer"}, -- montagne
    {0x4E393796, "Explorer Sport Trac"}, -- montagnepu
    {0x16C43D15, "Explorer XLT"}, -- montagnexl
    {0x91CA96EE, "Taycan"}, -- neon
    {0x4B70D427, "Harley-Davidson Night Rod"}, -- nightblade2
    {0xE550775B, "Continental GT"}, -- paragon
    {0x615872F5, "'71 Chevrolet Caprice"}, -- parkland
    {0xD80F4A44, "'92 Hummer H1"}, -- patriot3
    {0xE9805550, "Mitsubishi Eclipse"}, -- penumbra
    {0xD3BE5F0C, "'97 Mitsubishi Eclipse GSX"}, -- penumbraff
    {0x831A21D5, "'77 Firebird Trans Am"}, -- phoenix
    {0x59E0FBF3, "'72 Chevrolet El Camino"}, -- picador
    {0x20FE4623, "Chrysler 300C"}, -- pmp700
    {0xBB6B404F, "Cadillac Seville"}, -- primo
    {0x8A7C7AC3, "Primavera"}, -- ragno
    {0xA4D99B7D, "Model S"}, -- raiden
    {0x52DB01E0, "'86 Chevrolet K10"}, -- rancher
    {0xB802DD46, "'84 Hilux"}, -- rebel
    {0xD77E5276, "X5"}, -- reblagts
    {0x39DD8BB8, "F-150"}, -- reclaimer
    {0xB9AB1496, "'70 F-100"}, -- reclaimerclassic
    {0xA4A4E453, "Bronco"}, -- riata
    {0x457926D1, "'70 Bronco"}, -- riataclassic
    {0xF26CEFF9, "'82 Firebird"}, -- ruiner
    {0x4543B74D, "E-350 Van"}, -- rumpo
    {0x2EF89E46, "Yamaha YZ450F"}, -- sanchez
    {0xDDC0337E, "F-250 Crew Cab"}, -- sandking_4dr
    {0x5255A737, "F-250"}, -- sandkingxt
    {0xA774B5A6, "E 63 S"}, -- schafter3
    {0xCFF986EB, "E 63"}, -- schafters
    {0xFC878C91, "'85 3 Series"}, -- sentinelclassic2
    {0x4E4EFE36, "Suzuki GSX-R1000"}, -- sfb1000
    {0xAE679517, "LCF"}, -- shifter
    {0x875550CE, "Transit"}, -- shuttle
    {0x2B7F9DE3, "'56 F-100"}, -- slamvan
    {0x0AAA8B43, "Harley-Davidson Road King"}, -- sovereign107
    {0xCFB3870C, "E-350"}, -- speedo
    {0x5F1CDE43, "Sprinter"}, -- spritz
    {0xA6A7128A, "'68 Cutlass 442"}, -- stallion
    {0xA7EDE74D, "'98 Crown Victoria"}, -- stanier
    {0x2BD3B846, "'55 Fairlane"}, -- stanier55
    {0x33F2DEA5, "Crown Victoria"}, -- stanierg2
    {0x3ADB9758, "Civic Type R"}, -- sugoi
    {0x39DA2754, "IS 300"}, -- sultan
    {0xCC891FEB, "'61 Comet"}, -- sungrazer
    {0xB5D306A4, "Audi S3"}, -- tailgater2
    {0x1044926F, "Huracán"}, -- tempesta
    {0x3E3D1F59, "Divo"}, -- thrax
    {0x02E19879, "Chevrolet Kodiak"}, -- tiptruck
    {0xBA5334AC, "Urus"}, -- toros
    {0x31FF82BB, "'67 Cougar"}, -- transgressor
    {0x56D42971, "'72 Chevrolet Chevelle"}, -- tulip
    {0x1004EDA4, "'78 Chevrolet Malibu"}, -- tulip2
    {0xFD128DFD, "'74 Chevrolet Nova"}, -- vamos
    {0xA42FC3A5, "RC F"}, -- vectre
    {0x11CBC051, "FourTrax"}, -- verus
    {0x1635C007, "Chevrolet Camaro SS Convertible"}, -- vigero3
    {0x78529595, "Aventador"}, -- vitello
    {0xAE2CC02A, "Sienna"}, -- vivanite
    {0x56CDEE7D, "Cadillac CTS-V"}, -- vstr
    {0x62D848C4, "'81 Chevrolet S-10"}, -- walton
    {0xFE77EAE6, "Buick Regal"}, -- willard
    {0x8CF5CAE1, "Rolls-Royce Dawn"}, -- windsor2
    {0xDCBE2E3F, "'85 Chrysler Town & Country"}, -- woodland
    {0x070DA056, "J4"}, -- wymankitcar
    {0x47BBCF2E, "GLS"}, -- xls
    {0x6F946279, "'67 Chevrolet C10"}, -- yosemite
    {0x8EF5E388, "Chevrolet Silverado 1500"}, -- yosemite1500
    {0x3D29CD2B, "'74 Ford Econoline"}, -- youga2
    {0xB8E2AE18, "M6"}, -- zion2
    {0xDE05FB87, "Harley-Davidson Street Bob"}, -- zombieb
    {0xD757D97D, "Zerouno"}, -- zorrusso
    -- Existing full vehicle name labels, including dedicated variants.
    {0x002BABD1, "Dodge Ram 3500"}, -- bison3800
    {0x00EFB3CE, "'85 Chrysler Town & Country"}, -- woodland
    {0x01519F03, "Lincoln Navigator"}, -- landstalker2
    {0x02E02C1D, "Ford Bronco"}, -- riata
    {0x03D78E1A, "Mercedes-Benz GLS"}, -- xls
    {0x04958E4B, "Ferrari SF90 Stradale"}, -- italirsx
    {0x04F3BBF0, "'90 Buick Reatta"}, -- lasso
    {0x05A4A086, "Audi RS 7"}, -- animus
    {0x07273A7A, "Ford Mustang GT 5.0"}, -- dominator9
    {0x0794A2F3, "Harley-Davidson Road King"}, -- sovereign107
    {0x0A79F3CC, "Chrysler 300C"}, -- pmp700
    {0x0AD3DE5F, "Chevrolet Corvette C7"}, -- coquette
    {0x0C6D2ED0, "Ducati Streetfighter"}, -- lectro
    {0x0D9F285D, "Lamborghini Huracán"}, -- tempesta
    {0x0F6B1440, "Honda Civic Type R"}, -- sugoi
    {0x1009F931, "Porsche Taycan"}, -- neon
    {0x125D62D4, "'95 Ferrari F512 M"}, -- cheetah2
    {0x13E7F8DA, "KTM 500 EXC"}, -- manchez
    {0x13E8CB42, "'80 Chevrolet Impala"}, -- impaler6
    {0x176B6781, "Jeep Wrangler"}, -- mesa
    {0x182983EA, "Mercedes-AMG E 63"}, -- schafters
    {0x196C2053, "Toyota Tundra"}, -- contender
    {0x1A3D59DD, "'97 Mitsubishi Eclipse GSX"}, -- penumbraff
    {0x1A9460CE, "Lamborghini Aventador"}, -- vitello
    {0x1AB936B5, "BMW R nineT Racer"}, -- fcr
    {0x1AF56593, "Lamborghini Urus"}, -- toros
    {0x1E29D964, "Ford Expedition"}, -- aleutian
    {0x1F12C572, "Lamborghini Aventador"}, -- vitello
    {0x21B14035, "Ford Explorer Sport Trac"}, -- montagnepu
    {0x22050CBA, "Ford F-250 Crew Cab"}, -- sandking_4dr
    {0x22D2BE42, "McLaren Senna"}, -- emerus
    {0x232DA19A, "'65 Ford Mustang"}, -- dominatorclassic
    {0x2332B10F, "'19 Dodge Charger Hellcat"}, -- buffalo6
    {0x24B34D8D, "Chevrolet Camaro SS Convertible"}, -- vigero3
    {0x24CE6D0D, "'95 Chevrolet Impala SS"}, -- impaler5
    {0x25405521, "Harley-Davidson Night Rod"}, -- nightblade2
    {0x25B4B9EC, "Bentley Continental GT"}, -- paragon
    {0x26A8DD4E, "'98 Ford Crown Victoria"}, -- stanier
    {0x2949D15F, "Vespa Primavera"}, -- ragno
    {0x2A8BFA7C, "Rolls-Royce Cullinan"}, -- jubilee
    {0x2AA01198, "Kellison J4"}, -- wymankitcar
    {0x2ADB8EA2, "Ford F-150 Raptor"}, -- caracara4x4
    {0x2C42E1C5, "Rolls-Royce Dawn"}, -- windsor2
    {0x2C4CD136, "'65 Ford Mustang"}, -- dominatorclassic
    {0x2D545273, "'67 Ford Mustang Buggy"}, -- dominatorbuggy
    {0x2D7AA234, "Volkswagen Jetta"}, -- greta
    {0x2E82F914, "'32 Ford Model B"}, -- hustler
    {0x2EF0B157, "'85 Honda CRX"}, -- blista2
    {0x30B83C28, "BMW M6"}, -- zion2
    {0x315B509A, "Ford F-150"}, -- reclaimer
    {0x360A3663, "Lamborghini Huracán"}, -- tempesta
    {0x36FBBD2B, "'20 Chevrolet Malibu"}, -- meritlx
    {0x37526505, "Ducati Panigale V2"}, -- alvinov1
    {0x382D92B7, "'86 Chevrolet K10"}, -- rancher
    {0x38B0FA0D, "'70 Ford Bronco"}, -- riataclassic
    {0x39765D5C, "Chevrolet Silverado 1500"}, -- yosemite1500
    {0x39A13708, "Ferrari SF90 Stradale"}, -- italirsx
    {0x3AF51647, "'95 Dodge Ram 2500"}, -- bison900
    {0x3DB8889A, "Harley-Davidson Night Rod"}, -- nightblade2
    {0x3EC2313D, "Dodge Challenger Hellcat"}, -- gauntlet4
    {0x42910C28, "Ford LCF"}, -- shifter
    {0x43F1D7E8, "'72 Honda XL350"}, -- enduro
    {0x44196C58, "'55 Ford Fairlane"}, -- stanier55
    {0x44FC364E, "'72 Chevrolet El Camino"}, -- picador
    {0x4567AB75, "Harley-Davidson Street Bob"}, -- zombieb
    {0x476DDB38, "Honda CBR600RR"}, -- double
    {0x4894D561, "'70 Ford F-100"}, -- reclaimerclassic
    {0x48BF8226, "'95 Ferrari F512 M"}, -- cheetah2
    {0x4B0A8E93, "'70 Ford Ranchero"}, -- ganado
    {0x4F90B50D, "Italdesign Zerouno"}, -- zorrusso
    {0x543E4719, "'84 Toyota Hilux"}, -- rebel
    {0x55216069, "'82 Pontiac Firebird"}, -- ruiner
    {0x569FB1C7, "Rolls-Royce Dawn"}, -- windsor2
    {0x581BC633, "Kellison J4"}, -- wymankitcar
    {0x58B6BBAA, "'84 Chevrolet Silverado"}, -- bobcatxl
    {0x5BD64063, "Dodge Ram 1500"}, -- bison1800
    {0x5D28091B, "Suzuki GSX-R1000"}, -- sfb1000
    {0x60BBFFAF, "Ford Transit"}, -- shuttle
    {0x61C839A8, "'93 Lincoln Mark VIII"}, -- arcturus
    {0x6262A91E, "'73 Volkswagen Baja Bug"}, -- bfinjection4
    {0x62A81B50, "'92 Hummer H1"}, -- patriot3
    {0x63B8805A, "'61 Mercury Comet"}, -- sungrazer
    {0x64B018B5, "'72 AMC Javelin"}, -- deviant
    {0x64BBF62F, "Rolls-Royce Dawn"}, -- windsor2
    {0x6520B92A, "Buick Regal"}, -- willard
    {0x653FCCA9, "BMW X5"}, -- reblagts
    {0x667D0C36, "McLaren Senna"}, -- emerus
    {0x68141703, "Ford F-550"}, -- guardiantx2
    {0x68BE683D, "Ford F-250"}, -- sandkingxt
    {0x6A4449A6, "Chevrolet Kodiak"}, -- tiptruck
    {0x6AB23E6C, "Audi S3"}, -- tailgater2
    {0x6C2BDC21, "Ford Explorer"}, -- montagne
    {0x6C72BFB8, "Dodge Durango SRT 392"}, -- gresleyxt
    {0x6C96B42C, "'90 Nissan Skyline GT-R"}, -- elegy
    {0x6D9E413B, "Dodge Stratus"}, -- bogan
    {0x6E665ECF, "'85 Cadillac Fleetwood"}, -- emperor
    {0x6F77D629, "Pininfarina Battista"}, -- furia
    {0x729A76FE, "Toyota RAV4"}, -- allander
    {0x74E900D6, "Bentley Continental GT"}, -- paragon
    {0x75254F68, "Toyota Sienna"}, -- vivanite
    {0x7737E70B, "Ducati 1199 Panigale"}, -- carbonrs
    {0x775B729A, "'55 Chevrolet 3100"}, -- declasse500
    {0x780A94AF, "Ducati 1199 Panigale"}, -- carbonrs
    {0x78E22BB0, "Yamaha YZ450F"}, -- sanchez
    {0x79E49649, "BMW M2"}, -- cypher
    {0x7A60A59D, "Bugatti Divo"}, -- thrax
    {0x7AE06D5E, "Porsche 718 Cayman"}, -- growler
    {0x7B29426E, "Ducati Scrambler"}, -- esskey
    {0x7D34F7FD, "'96 Lamborghini Diablo"}, -- infernus2
    {0x7E5A811A, "'72 Harley-Davidson XR750"}, -- cliffhanger
    {0x7FCE9F46, "Ford E-350"}, -- speedo
    {0x8006F112, "Cadillac Seville"}, -- primo
    {0x8053560D, "Range Rover"}, -- baller8
    {0x82578848, "'64 Shelby Daytona Coupe"}, -- mambagt
    {0x832D816C, "Porsche 911"}, -- comet7
    {0x86DA4ECE, "'95 Nissan Patrol"}, -- hellion
    {0x87881428, "Jaguar XE SV Project 8"}, -- jugular
    {0x8B58BFEF, "Bentley Continental GT"}, -- paragon
    {0x8B6CCF05, "Dodge Durango"}, -- dorado
    {0x8B80361F, "'65 Buick Riviera"}, -- buccaneer
    {0x8C81A736, "Bugatti Divo"}, -- thrax
    {0x8D8D4E37, "Bugatti Divo"}, -- thrax
    {0x8E1E525F, "Mercedes-Benz Sprinter"}, -- spritz
    {0x8EA76150, "'74 Chevrolet Nova"}, -- vamos
    {0x91AA392F, "Bugatti Divo"}, -- thrax
    {0x91B675B1, "Dodge Viper SRT"}, -- banshee
    {0x93172C90, "'71 Chevrolet Caprice"}, -- parkland
    {0x934A9470, "'65 Ford Mustang"}, -- dominatorclassic
    {0x93CE7A63, "Dodge Viper SRT"}, -- banshee
    {0x95232555, "McLaren Senna"}, -- emerus
    {0x98952249, "Yamaha YZ450F"}, -- sanchez
    {0x9A21708C, "Ford Taurus"}, -- lowline
    {0x9B2A43F1, "Porsche Cayenne"}, -- astron
    {0x9C5545C3, "Dodge Challenger Hellcat"}, -- gauntlet4
    {0xA16B8DAD, "Chevrolet Ambulance"}, -- ambulance
    {0xA28F5649, "'74 Ford Econoline"}, -- youga2
    {0xA3D5D25F, "Dodge Viper SRT"}, -- banshee
    {0xA440C8FC, "Lamborghini Huracán"}, -- tempesta
    {0xA5124652, "'81 Chevrolet S-10"}, -- walton
    {0xA5B4D110, "Mercedes-AMG G 63"}, -- dubsta
    {0xA7795BF5, "'85 Toyota Corolla AE86"}, -- futo
    {0xA815AEAD, "Polaris Ranger"}, -- blast
    {0xAA04CA1B, "Ducati Panigale V2"}, -- alvinov1
    {0xAA84C049, "'98 Chevrolet Express"}, -- burrito
    {0xAA9D4987, "Dodge Grand Caravan"}, -- minivan
    {0xAB03C968, "Ford Explorer XLT"}, -- montagnexl
    {0xAB74FB7E, "Ford Crown Victoria"}, -- stanierg2
    {0xABBF56DC, "Ducati 1199 Panigale"}, -- carbonrs
    {0xAC03A3D8, "Chevrolet Corvette C8"}, -- coquette4
    {0xAC6D0503, "Ford Mustang GT SN95"}, -- dominator7
    {0xAD6841A4, "Chevrolet Corvette C8"}, -- coquette4
    {0xAE5589AF, "'65 Lincoln Continental"}, -- chino
    {0xAE9B5D13, "Audi S5 Coupe"}, -- drafter
    {0xAF6BDA09, "'07 Dodge Charger"}, -- buffalo
    {0xAFD6A98F, "Pininfarina Battista"}, -- furia
    {0xAFDBAF06, "Chevrolet Suburban"}, -- granger
    {0xB06635E3, "Infiniti G35"}, -- fr36
    {0xB0985881, "Ford E-350 Van"}, -- rumpo
    {0xB304CC86, "Chevrolet Silverado 1500"}, -- yosemite1500
    {0xB41A0090, "'59 Cadillac DeVille"}, -- devanity
    {0xB4AE0285, "Honda FourTrax"}, -- verus
    {0xB5284392, "Tesla Model S"}, -- raiden
    {0xB621BB11, "McLaren Senna"}, -- emerus
    {0xB71CBC3B, "Toyota Avalon"}, -- intruder
    {0xB746B54D, "Ferrari F12berlinetta"}, -- carbonizzare
    {0xB7E993A4, "Toyota Camry"}, -- asterope2
    {0xBBA84B85, "Mercedes-AMG E 63 S"}, -- schafter3
    {0xBDFA58ED, "Dodge Viper SRT"}, -- banshee
    {0xBF18F3F3, "Ferrari F12berlinetta"}, -- carbonizzare
    {0xC089CE72, "Honda Accord Sport"}, -- chavosxs
    {0xC1154DE3, "'77 Pontiac Firebird Trans Am"}, -- phoenix
    {0xC1D11AFE, "Lamborghini Urus"}, -- toros
    {0xC2F208EC, "Porsche 718 Cayman"}, -- growler
    {0xC35FE33B, "'67 Chevrolet C10"}, -- yosemite
    {0xC3644CBE, "Rolls-Royce Cullinan"}, -- jubilee
    {0xC3AF42E9, "Ferrari SF90 Stradale"}, -- italirsx
    {0xC48E95BE, "Mitsubishi Eclipse"}, -- penumbra
    {0xC49DDACD, "Lexus IS 300"}, -- sultan
    {0xC5B0F5B4, "Jeep Gladiator"}, -- kamacho
    {0xC66A58A5, "'64 Chevrolet Corvette Sting Ray"}, -- coquette2
    {0xCA01C28C, "'85 BMW 3 Series"}, -- sentinelclassic2
    {0xCA3AACE3, "'67 Mercury Cougar"}, -- transgressor
    {0xCCB8D69C, "'92 Buick Skylark"}, -- grouse
    {0xCE9276A1, "Lexus RC F"}, -- vectre
    {0xCEB2100D, "Range Rover Sport"}, -- baller2
    {0xCED624DA, "Ford Mustang GT"}, -- dominator
    {0xD237D00E, "Harley-Davidson Night Rod"}, -- nightblade2
    {0xD3E08B82, "Pininfarina Battista"}, -- furia
    {0xD4569B5A, "Range Rover"}, -- baller8
    {0xD858AB9A, "'77 Cadillac Eldorado"}, -- manana
    {0xD8B94E26, "'88 Porsche 911"}, -- cometretro
    {0xDA0BD96D, "Jaguar XE SV Project 8"}, -- jugular
    {0xDA589323, "Chevrolet Suburban LTZ"}, -- granger3600lx
    {0xDA77110C, "Yamaha YZ450F"}, -- sanchez
    {0xDAFD6E67, "Dodge Ram"}, -- bison
    {0xDB32E778, "Suzuki GSX-R1000"}, -- sfb1000
    {0xDF04B729, "Dodge Challenger Hellcat"}, -- gauntlet4
    {0xDF9D1E88, "Bugatti Divo"}, -- thrax
    {0xE2BAB2E4, "'50 Mercury Eight"}, -- hermes
    {0xE417604B, "Yamaha Raptor 700"}, -- blazer4
    {0xE45CDD23, "Ducati 1199 Panigale"}, -- carbonrs
    {0xE69BAC05, "'78 Chevrolet Malibu"}, -- tulip2
    {0xE887C3B6, "Chevrolet Sonic"}, -- akane
    {0xE8CB8702, "'96 Toyota Aristo"}, -- feroci
    {0xE9BFB74A, "Lamborghini Aventador"}, -- vitello
    {0xE9CA2331, "Lamborghini Aventador"}, -- vitello
    {0xEA84C752, "Ford Monster Truck"}, -- marshall
    {0xEFB7D88F, "'70 Dodge Challenger"}, -- gauntlet5
    {0xF1E183E3, "Harley-Davidson Street Bob"}, -- zombieb
    {0xF3575FF2, "Cadillac CTS-V"}, -- vstr
    {0xF61364C4, "Dodge Viper SRT"}, -- banshee
    {0xF66762D6, "'72 Chevrolet Chevelle"}, -- tulip
    {0xF8B250DA, "Harley-Davidson Street Bob"}, -- zombieb
    {0xF8FC087D, "Mercedes-AMG G 63"}, -- dubsta
    {0xF9529437, "Bentley Continental GT"}, -- paragon
    {0xFA954786, "Cadillac Escalade"}, -- cavalcade3
    {0xFDE424E7, "'56 Ford F-100"}, -- slamvan
    {0xFEF27923, "'68 Oldsmobile Cutlass 442"}, -- stallion
    -- 27 existing make overrides with a consistent catalog assignment.
    {0x2283966D, "Toyota"}, -- Karin
    {0x2C051A39, "Lincoln"}, -- Dundreary
    {0x377360E3, "Infiniti"}, -- Fathom
    {0x388872FF, "Bugatti"}, -- Truffade
    {0x3D60C83D, "Ferrari"}, -- Grotti
    {0x4FB08E27, "Chevrolet"}, -- Invetero
    {0x55176180, "Porsche"}, -- Pfister
    {0x59489036, "Bentley"}, -- Ascot
    {0x60BC6183, "Mercury"}, -- Sirius
    {0x60D20B39, "Italdesign"}, -- Granforma
    {0x700921DC, "Kellison"}, -- Reynolds
    {0x705B85BD, "Tesla"}, -- Coil
    {0x75D5817E, "Oldsmobile"}, -- Classique
    {0x9257F5D5, "Nissan"}, -- Annis
    {0x928D8F43, "Land Rover"}, -- Gallivanter
    {0x9E9CFC9D, "Vespa"}, -- Taci
    {0x9F5DEAEA, "BMW"}, -- Übermacht
    {0xA449DAD3, "Pontiac"}, -- Imponte
    {0xA5EA3D46, "Lexus"}, -- Emperor
    {0xAD7B0D61, "McLaren"}, -- Progen
    {0xBC06A36A, "Lamborghini"}, -- Pegassi
    {0xCFBB35AA, "Mercedes-Benz"}, -- Benefactor
    {0xD425FE2C, "Ford"}, -- Vapid
    {0xE70FDAE9, "Jaguar"}, -- Ocelot
    {0xF6776436, "Pininfarina"}, -- Piccia
    {0xF6CC87D3, "Honda"}, -- Dinka
    {0xFBCEA1B7, "Ducati"}, -- Principe
    -- Additional model-specific variants. D09E6BCD belongs to ambulance2 as well.
    {0x025F4E84, "Audi S5 Coupe"}, -- drafter
    {0x0284BF88, "Chevrolet Silverado 1500"}, -- yosemite1500
    {0x07935274, "'67 Chevrolet C10"}, -- yosemite
    {0x0881C14E, "Suzuki GSX-R1000"}, -- sfb1000
    {0x09F8D750, "'50 Mercury Eight"}, -- hermes
    {0x190A0949, "Dodge Ram 3500"}, -- bison3800
    {0x2CE8C1E0, "'20 Chevrolet Malibu"}, -- meritlx
    {0x2D22FA8D, "'95 Dodge Ram 2500"}, -- bison900
    {0x3A96D083, "'97 Mitsubishi Eclipse GSX"}, -- penumbraff
    {0x3D3FA7D9, "'72 Chevrolet El Camino"}, -- picador
    {0x3EEB5437, "'81 Chevrolet S-10"}, -- walton
    {0x4135760F, "'72 AMC Javelin"}, -- deviant
    {0x451F9125, "'80 Chevrolet Impala"}, -- impaler6
    {0x46E6CA25, "'72 AMC Javelin"}, -- deviant
    {0x4AA25307, "Harley-Davidson Street Bob"}, -- zombieb
    {0x542676C6, "'90 Buick Reatta"}, -- lasso
    {0x55CA9055, "Chrysler 300C"}, -- pmp700
    {0x5BAB7D3F, "Rolls-Royce Dawn"}, -- windsor2
    {0x5C6DB91F, "'73 Volkswagen Baja Bug"}, -- bfinjection4
    {0x5D8D764D, "Audi S3"}, -- tailgater2
    {0x629D02CC, "'64 Shelby Daytona Coupe"}, -- mambagt
    {0x636B832E, "'64 Shelby Daytona Coupe"}, -- mambagt
    {0x667E1AD0, "Cadillac Escalade"}, -- cavalcade3
    {0x69F6929E, "'78 Chevrolet Malibu"}, -- tulip2
    {0x742044F6, "'55 Chevrolet 3100"}, -- declasse500
    {0x7632B9C2, "'07 Dodge Charger"}, -- buffalo
    {0x7A64F672, "'74 Ford Econoline"}, -- youga2
    {0x850EB5A6, "'92 Buick Skylark"}, -- grouse
    {0x866FC728, "'95 Chevrolet Impala SS"}, -- impaler5
    {0x909C7668, "Yamaha Raptor 700"}, -- blazer4
    {0x91CBDDAA, "Chevrolet Suburban LTZ"}, -- granger3600lx
    {0x981CF7EA, "Dodge Challenger Hellcat"}, -- gauntlet4
    {0x98653EB9, "'71 Chevrolet Caprice"}, -- parkland
    {0xA0ABD19C, "Ducati 1199 Panigale"}, -- carbonrs
    {0xA2E8FF9E, "'92 Hummer H1"}, -- patriot3
    {0xA4C91100, "'85 Chrysler Town & Country"}, -- woodland
    {0xA6818353, "'19 Dodge Charger Hellcat"}, -- buffalo6
    {0xAA3B9841, "'85 Cadillac Fleetwood"}, -- emperor
    {0xB1377CD4, "'70 Dodge Challenger"}, -- gauntlet5
    {0xB3B4BC71, "Chevrolet Silverado 1500"}, -- yosemite1500
    {0xB53451E9, "'84 Chevrolet Silverado"}, -- bobcatxl
    {0xCDA6A1A1, "'98 Chevrolet Express"}, -- burrito
    {0xD44CF553, "'86 Chevrolet K10"}, -- rancher
    {0xE74AD09B, "'77 Cadillac Eldorado"}, -- manana
    {0xE8162FA5, "Dodge Ram 1500"}, -- bison1800
    {0xED00EFBA, "'72 Harley-Davidson XR750"}, -- cliffhanger
    {0xF58270E3, "'65 Buick Riviera"}, -- buccaneer
    {0xF703A778, "Harley-Davidson Road King"}, -- sovereign107
    {0xFA83B7DA, "'59 Cadillac DeVille"}, -- devanity
    {0xFB7F4F4B, "Dodge Durango SRT 392"}, -- gresleyxt
    {0xFF93B502, "'72 Chevrolet Chevelle"}, -- tulip
}
local shared = {
    {0x3D9CC777, " "}, -- Mer-Can
    {0x43F665B1, " "}, -- Albany
    {0x555CBC21, " "}, -- BF
    {0x5E278718, " "}, -- Buckingham
    {0x64A6746F, " "}, -- Maibatsu
    {0x705F9089, " "}, -- Western
    {0x737DAEC2, " "}, -- Willard
    {0x844F38F7, " "}, -- Schyster
    {0x8E3131D9, " "}, -- Declasse
    {0xA0BE9A09, " "}, -- Mammoth
    {0xACD7918C, " "}, -- Nagasaki
    {0xC1F2E09D, " "}, -- Obey
    {0xC33EC64C, " "}, -- Bravado
    {0xE2640AF2, " "}, -- Canis
}
local function log(s) vise.log("[VCRB 2.6] " .. s) end
local function startNames()
    if not vise.gameui or type(vise.gameui.text_override) ~= "function" then
        log("Game UI overrides unavailable. Check VISE, Luau and Game UI.")
        return
    end
    local expected = #labels + (if hideShared then #shared else 0)
    local pending, retry = labels, {}
    local at, round, waitFrames, count = 1, 1, 0, 0
    local lastError, failedKey, phase, done = "", "", 1, false
    local function step()
        if done then return end
        if waitFrames > 0 then waitFrames -= 1 return end
        for i = at, math.min(at + 23, #pending) do
            local pair = pending[i]
            local ok, accepted, err = pcall(vise.gameui.text_override, pair[1], pair[2])
            if ok and accepted == true then
                count += 1
            else
                lastError = tostring(if ok then err else accepted)
                failedKey = string.format("0x%08X",pair[1])
                table.insert(retry,pair)
            end
            at += 1
        end
        if at <= #pending then return end
        if #retry > 0 and round < 3 then
            pending,retry,at,round,waitFrames = retry,{},1,round+1,180*round
            return
        end
        if #retry == 0 and phase == 1 and hideShared then
            pending,at,round,phase = shared,1,1,2
            return
        end
        done = true
        log(string.format("English labels submitted: %d/%d.",count,expected))
        if #retry > 0 then
            log(string.format("%d rejected. Last label %s. %s. Check other text mods.",#retry,failedKey,string.sub(lastError,1,100)))
            if phase == 1 and hideShared then
                log("Shared prefixes kept because vehicle labels were incomplete.")
            end
        end
    end
    vise.on_tick(step)
end
startNames()
-- An optional, read-only identification panel. No entity reads until Shift+F7.
local function addInspector()
    if not (vise.input and vise.ui and vise.native and type(vise.ui.on_hud)=="function"
        and type(vise.ui.draw_text)=="function" and type(vise.input.is_down)=="function"
        and type(vise.input.just_pressed)=="function" and type(vise.native.available)=="function"
        and type(vise.native.call)=="function" and type(vise.native.handle_valid)=="function") then return end
    local models = {
        ["0X81C17FD1616D25F4"] = {"akane", "Chevrolet Sonic", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X96CED66C211414ED"] = {"aleutian", "Ford Expedition", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XF6A2671DB763F034"] = {"allander", "Toyota RAV4", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X303FCE14BF767611"] = {"alvinov1", "Ducati Panigale V2", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X3B0670BEA7102573"] = {"ambulance", "Chevrolet Ambulance", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XDA58F0E6EFC40711"] = {"animus", "Audi RS 7", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X6CA96923A869BA29"] = {"arcturus", "'93 Lincoln Mark VIII", "Check variants of hood"},
        ["0X3E06C57806FDECD2"] = {"asterope2", "Toyota Camry", "Check variants of hood"},
        ["0X233129AD7F008CCF"] = {"astron", "Porsche Cayenne", "Check variants of hood, spoiler"},
        ["0XAC66DA55BED1EB5F"] = {"baller2", "Range Rover Sport", "Check variants of hood"},
        ["0X40992EE4E6B8203D"] = {"baller8", "Range Rover", "Check variants of hood"},
        ["0X4892BE1F9E76DE37"] = {"banshee", "Dodge Viper SRT", "Check variants of hood"},
        ["0XE1548070616D0EAA"] = {"bfinjection4", "'73 Volkswagen Baja Bug", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X81BDC927EE9C8D03"] = {"bison", "Dodge Ram", "Both front doors, tailgate"},
        ["0X090032E09079F6FE"] = {"bison1800", "Dodge Ram 1500", "Hood and both front doors"},
        ["0X8F3AF4A6D6096AE5"] = {"bison3800", "Dodge Ram 3500", "Check variants of rear panel"},
        ["0X6034E585C058FD02"] = {"bison4", "'95 Dodge Ram", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X9F29DF31FB88898F"] = {"bison900", "'95 Dodge Ram 2500", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XFDA9BEA1D416F987"] = {"blast", "Polaris Ranger", "Hood, side panels, cargo bed and steering wheel"},
        ["0XF72D33977C9E3BBB"] = {"blazer4", "Yamaha Raptor 700", "Front rack, side panels, wheels and rear body"},
        ["0X2C2AED8CDC208C27"] = {"blista2", "'85 Honda CRX", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X5003005B5D442414"] = {"bobcatxl", "'84 Chevrolet Silverado", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XF2AE22B4FF884488"] = {"bogan", "Dodge Stratus", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X5E9E7A5F19DC7A1A"] = {"buccaneer", "'65 Buick Riviera", "Check variants of hood, rear panel"},
        ["0X4A107770FE63D53A"] = {"buffalo", "'07 Dodge Charger", "Check variants of hood"},
        ["0X006FB8715D528CAE"] = {"buffalo6", "'19 Dodge Charger Hellcat", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X6D2E53BDC0867BE1"] = {"burrito", "'98 Chevrolet Express", "Driver-side rear door and both front fenders"},
        ["0X72FF33CB56CBAFCB"] = {"caracara4x4", "Ford F-150 Raptor", "Check variants of rear panel"},
        ["0XAB50F48174204E80"] = {"carbonizzare", "Ferrari F12berlinetta", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X736D06980A834213"] = {"carbonrs", "Ducati 1199 Panigale", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XE10EC77986103679"] = {"cavalcade3", "Cadillac Escalade", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X08B52B6B0C6D8F2C"] = {"chavosxs", "Honda Accord Sport", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XA7F6AF9F0637077C"] = {"cheetah2", "'95 Ferrari F512 M", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X6B51DDE796318472"] = {"chino", "'65 Lincoln Continental", "Check variants of hood, rear panel, roof"},
        ["0X0664E3ECEF2012C2"] = {"cliffhanger", "'72 Harley-Davidson XR750", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XF061C09618DF81F2"] = {"comet7", "Porsche 911", "Check variants of hood"},
        ["0XD13C87879EDBAE35"] = {"cometretro", "'88 Porsche 911", "Check variants of hood, rear panel"},
        ["0XDEAC79748CD8CB2C"] = {"contender", "Toyota Tundra", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XEAAF21F38026627D"] = {"coquette", "Chevrolet Corvette C7", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XD71B36A1BD18A62C"] = {"coquette2", "'64 Chevrolet Corvette Sting Ray", "Check variants of roof"},
        ["0X96F79E5E3405B7E9"] = {"coquette4", "Chevrolet Corvette C8", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X321B763D05866BAD"] = {"cypher", "BMW M2", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XB9B9435DF4F32CE5"] = {"declasse500", "'55 Chevrolet 3100", "Check variants of hood, fenders"},
        ["0XE0E74980BEB45423"] = {"devanity", "'59 Cadillac DeVille", "Check variants of rear panel"},
        ["0XA6476A758597B199"] = {"deviant", "'72 AMC Javelin", "Check variants of rear panel"},
        ["0X01A1AE9AB2380F78"] = {"dominator", "Ford Mustang GT", "Check variants of hood"},
        ["0XC9B18CF6B7CCF553"] = {"dominator7", "Ford Mustang GT SN95", "Check variants of hood"},
        ["0X72D7BF7ED381CA0C"] = {"dominator9", "Ford Mustang GT 5.0", "Check variants of hood"},
        ["0X10B562DEC1E138AA"] = {"dominatorbuggy", "'67 Ford Mustang Buggy", "Check variants of hood"},
        ["0X5C47104599AA0B25"] = {"dominatorclassic", "'65 Ford Mustang", "Check variants of hood"},
        ["0X109C27150483CB0F"] = {"dorado", "Dodge Durango", "Check variants of hood"},
        ["0XBBE573F0B7DA49A8"] = {"double", "Honda CBR600RR", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X23C17EE8ED35894A"] = {"drafter", "Audi S5 Coupe", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X2E0B7176D1978A5C"] = {"dubsta", "Mercedes-AMG G 63", "Check variants of hood, fenders, grille and bumper, spare wheel"},
        ["0XD3A19CECE719C563"] = {"elegy", "'90 Nissan Skyline GT-R", "Check variants of hood"},
        ["0X9132B1FA6B156C7C"] = {"emerus", "McLaren Senna", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X8DB3B5E206EACA67"] = {"emperor", "'85 Cadillac Fleetwood", "Check variants of rear panel"},
        ["0XC63881012176A9D4"] = {"enduro", "'72 Honda XL350", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X87B6C9B709DD0B2F"] = {"esskey", "Ducati Scrambler", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XC7F646CD87F9A2F4"] = {"fcr", "BMW R nineT Racer", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X096412BE222F408B"] = {"feroci", "'96 Toyota Aristo", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XD8AD81C94214C243"] = {"fr36", "Infiniti G35", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X53A3F4AE497E0C3B"] = {"furia", "Pininfarina Battista", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4C4015FEB328AF2C"] = {"futo", "'85 Toyota Corolla AE86", "Check variants of rear panel"},
        ["0X65A46D35B8A9CFAD"] = {"ganado", "'70 Ford Ranchero", "Check variants of fenders, rear panel"},
        ["0X1E4C5B339626C217"] = {"gauntlet4", "Dodge Challenger Hellcat", "Check variants of hood"},
        ["0X89A0FB6C8537830E"] = {"gauntlet5", "'70 Dodge Challenger", "Check variants of hood, fenders"},
        ["0X1226EFAFEE3CCE80"] = {"granger", "Chevrolet Suburban", "Tailgate and both front doors"},
        ["0XEAA63C6E490A96D5"] = {"granger3600lx", "Chevrolet Suburban LTZ", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X879E06ECBD2569E2"] = {"gresleyxt", "Dodge Durango SRT 392", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X1A57DBC37E9F7092"] = {"greta", "Volkswagen Jetta", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XD9B8ECE077B55D68"] = {"grouse", "'92 Buick Skylark", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X45F41128D3E3CCE2"] = {"growler", "Porsche 718 Cayman", "Check variants of hood"},
        ["0XA3BA78A119B73731"] = {"guardiantx2", "Ford F-550", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XFDF0D712CD97F52C"] = {"hellion", "'95 Nissan Patrol", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XD15B07BA93B816BD"] = {"hermes", "'50 Mercury Eight", "Trunk and both front fenders"},
        ["0X2F81C06CC0A606B0"] = {"hustler", "'32 Ford Model B", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XA8F68CE7E46E0D83"] = {"impaler5", "'95 Chevrolet Impala SS", "Check variants of hood, rear panel"},
        ["0X263BED25BE0A4AFA"] = {"impaler6", "'80 Chevrolet Impala", "Check variants of rear panel"},
        ["0X541613F9417C82BA"] = {"infernus2", "'96 Lamborghini Diablo", "Check variants of hood"},
        ["0XF859BABFBA9680C7"] = {"intruder", "Toyota Avalon", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XFC18EF4CCE88602D"] = {"italirsx", "Ferrari SF90 Stradale", "Check variants of hood"},
        ["0XDFEDAFE6AF0544CA"] = {"jubilee", "Rolls-Royce Cullinan", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X910B1F8191B0BE04"] = {"jugular", "Jaguar XE SV Project 8", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X42DC813EB4C33611"] = {"kamacho", "Jeep Gladiator", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X0969E976D376E60B"] = {"landstalker2", "Lincoln Navigator", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XEBFC100021CE01E2"] = {"lasso", "'90 Buick Reatta", "Check variants of hood"},
        ["0X3E6C5CF47EB6609D"] = {"lectro", "Ducati Streetfighter", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XE72C86983FEF4C16"] = {"lowline", "Ford Taurus", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X7BC49229355A3150"] = {"mambagt", "'64 Shelby Daytona Coupe", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X3FF96578A9E94CCE"] = {"manana", "'77 Cadillac Eldorado", "Check variants of roof"},
        ["0X502184DCCEADEC47"] = {"manchez", "KTM 500 EXC", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X218ED6596DF2B209"] = {"marshall", "Ford Monster Truck", "Check variants of rear panel"},
        ["0XD955DFF62D34D472"] = {"meritlx", "'20 Chevrolet Malibu", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XBFB1B6CF400D352A"] = {"mesa", "Jeep Wrangler", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XAFB9906D03F76A66"] = {"minivan", "Dodge Grand Caravan", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XAB8A9425D879B1C4"] = {"montagne", "Ford Explorer", "Check variants of hood"},
        ["0XF8725D4D916C3935"] = {"montagnepu", "Ford Explorer Sport Trac", "Check variants of rear panel"},
        ["0XA50F1E0137DD851F"] = {"montagnexl", "Ford Explorer XLT", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XE37CF089BDAFE9F0"] = {"neon", "Porsche Taycan", "Check variants of hood"},
        ["0XA31EFFE428B7274C"] = {"nightblade2", "Harley-Davidson Night Rod", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XD97CB42A0C5CC67D"] = {"paragon", "Bentley Continental GT", "Check variants of hood"},
        ["0XB0BE6E84D970FC62"] = {"parkland", "'71 Chevrolet Caprice", "Check variants of hood, rear panel"},
        ["0X4F973E5E23201EB3"] = {"patriot3", "'92 Hummer H1", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XF213540D1A44A7F7"] = {"penumbra", "Mitsubishi Eclipse", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XAB82B7E169E2278E"] = {"penumbraff", "'97 Mitsubishi Eclipse GSX", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X7D409A35DAD5745B"] = {"phoenix", "'77 Pontiac Firebird Trans Am", "Check variants of grille and bumper"},
        ["0X0BF60E4074345147"] = {"picador", "'72 Chevrolet El Camino", "Tailgate and both front fenders"},
        ["0X3907B800D6180FB1"] = {"pmp700", "Chrysler 300C", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X334A71C4C0F2E29E"] = {"primo", "Cadillac Seville", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X5CC62112F58B4E42"] = {"ragno", "Vespa Primavera", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XF2126B1FE8E6E83C"] = {"raiden", "Tesla Model S", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XFDC2384703533C75"] = {"rancher", "'86 Chevrolet K10", "Tailgate and both front fenders"},
        ["0XE6D023B848F1A02C"] = {"rebel", "'84 Toyota Hilux", "Both front fenders"},
        ["0X98DF87F7F6F8963D"] = {"reblagts", "BMW X5", "Check variants of hood"},
        ["0X2C53994D504CB073"] = {"reclaimer", "Ford F-150", "Check variants of rear panel"},
        ["0X272CFEA2B47C0A26"] = {"reclaimerclassic", "'70 Ford F-100", "Check variants of rear panel"},
        ["0X1798B68C10F9C5D6"] = {"riata", "Ford Bronco", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XFD9FB6022CD2E727"] = {"riataclassic", "'70 Ford Bronco", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XFD7543F31248CA3A"] = {"ruiner", "'82 Pontiac Firebird", "Check variants of hood"},
        ["0XF1F7FF01F23FE089"] = {"rumpo", "Ford E-350 Van", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X10D323D555AC74DB"] = {"sanchez", "Yamaha YZ450F", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X5414B212485DF7C9"] = {"sandking_4dr", "Ford F-250 Crew Cab", "Check variants of rear panel"},
        ["0X0BC314DB3E5FF14F"] = {"sandkingxt", "Ford F-250", "Check variants of rear panel"},
        ["0X503D4B6178ED53FF"] = {"schafter3", "Mercedes-AMG E 63 S", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XFC18BB001EEEAB2F"] = {"schafters", "Mercedes-AMG E 63", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4956E53AFB9AE09A"] = {"sentinelclassic2", "'85 BMW 3 Series", "Check variants of hood, rear panel"},
        ["0X074C429DDE950BC5"] = {"sfb1000", "Suzuki GSX-R1000", "Tank, fairings, fenders, wheel centers and rear"},
        ["0X72B512241F9BB986"] = {"shifter", "Ford LCF", "Both rear doors"},
        ["0XC38702A78B32861B"] = {"shuttle", "Ford Transit", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XC5101D817A676095"] = {"slamvan", "'56 Ford F-100", "Check variants of hood"},
        ["0X9E726DFFC8D22DEC"] = {"sovereign107", "Harley-Davidson Road King", "Front mudguard"},
        ["0XFBE64412FD712CE6"] = {"speedo", "Ford E-350", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XCECE28CC3ED61D3E"] = {"spritz", "Mercedes-Benz Sprinter", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X48AE8B3AD2BCF538"] = {"stallion", "'68 Oldsmobile Cutlass 442", "Check variants of hood, fenders, rear panel, roof"},
        ["0X72373068D9E0599E"] = {"stanier", "'98 Ford Crown Victoria", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XE5735C4129014981"] = {"stanier55", "'55 Ford Fairlane", "Check variants of hood, fenders, rear panel"},
        ["0XBF0A70C52349C98F"] = {"stanierg2", "Ford Crown Victoria", "Check variants of hood"},
        ["0X370BE17E0B6B7ED5"] = {"sugoi", "Honda Civic Type R", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X17E47FD641C94862"] = {"sultan", "Lexus IS 300", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4491DD0C59FF2889"] = {"sungrazer", "'61 Mercury Comet", "Check variants of hood, fenders"},
        ["0X973E6181F0D879DD"] = {"tailgater2", "Audi S3", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XC5DFEB180225A12A"] = {"tempesta", "Lamborghini Huracán", "Check variants of hood"},
        ["0X98616824B640027A"] = {"thrax", "Bugatti Divo", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X81641535832FBD74"] = {"tiptruck", "Chevrolet Kodiak", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XA01897A6CC17886A"] = {"toros", "Lamborghini Urus", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X72439F02BA1A9AC3"] = {"transgressor", "'67 Mercury Cougar", "Check variants of hood, rear panel"},
        ["0X3D45E1E69EC09232"] = {"tulip", "'72 Chevrolet Chevelle", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X606B327520962239"] = {"tulip2", "'78 Chevrolet Malibu", "Check variants of rear panel"},
        ["0X4D2A4F546914F0A4"] = {"vamos", "'74 Chevrolet Nova", "Check variants of hood, fenders, rear panel"},
        ["0XCAD62DB35E82D608"] = {"vectre", "Lexus RC F", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4B82320CC5293143"] = {"verus", "Honda FourTrax", "Front rack, side panels, wheels and rear body"},
        ["0X30034415462A23E1"] = {"vigero3", "Chevrolet Camaro SS Convertible", "Check variants of hood"},
        ["0XB6D4DCD1E5ACCBE0"] = {"vitello", "Lamborghini Aventador", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XBCAF15C845737BDD"] = {"vivanite", "Toyota Sienna", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XFD47A5EC186F2E11"] = {"vstr", "Cadillac CTS-V", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XB74B3DC9EF39491E"] = {"walton", "'81 Chevrolet S-10", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0XB30F87FE30CA5AC0"] = {"willard", "Buick Regal", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0XE35F4C932B2E9C3F"] = {"windsor2", "Rolls-Royce Dawn", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X78BDE0055076A5DE"] = {"woodland", "'85 Chrysler Town & Country", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4D7D198C1208432D"] = {"wymankitcar", "Kellison J4", "Grille, trunk, fenders, wheel centers and steering wheel"},
        ["0X4BAA0F622BBAB2AD"] = {"xls", "Mercedes-Benz GLS", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X3A3B70BC9FAEDEE9"] = {"yosemite", "'67 Chevrolet C10", "Check variants of hood"},
        ["0X896C98E9E590C2EB"] = {"yosemite1500", "Chevrolet Silverado 1500", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X9694FFEC76339500"] = {"youga2", "'74 Ford Econoline", "Grille, side doors, rear doors or tailgate and wheels"},
        ["0X460AE9E4BC7992D1"] = {"zion2", "BMW M6", "Check variants of hood"},
        ["0XABC6A0AF403D7B74"] = {"zombieb", "Harley-Davidson Street Bob", "Tank, fairings, fenders, wheel centers and rear"},
        ["0XE2DB600C92AC9F01"] = {"zorrusso", "Italdesign Zerouno", "Check variants of hood"},
    }
    local enabled = false
    local last, current = nil, nil
    local hint = "Enter the vehicle to identify it."
    local waitTime = 0
    local function readModel()
        local call = vise.native.call
        local ok = vise.native.handle_valid
        local ped = call("PLAYER::PLAYER_PED_ID","->h")
        if not ok(ped) then return nil end
        local car = call("PED::GET_VEHICLE_PED_IS_USING","h,b->h",ped,false)
        if not ok(car) or not call("ENTITY::DOES_ENTITY_EXIST","h->b",car) then return nil end
        if not call("ENTITY::IS_ENTITY_A_VEHICLE","h->b",car) then return nil end
        local key = call("ENTITY::GET_ENTITY_MODEL","h->u64",car)
        if type(key)~="string" then return nil end
        return string.upper(key)
    end
    vise.on_tick(function(dt)
        if vise.input.is_down("SHIFT") and vise.input.just_pressed("F7") then
            enabled = not enabled
            waitTime = 0
            current, last = nil, nil
            hint = "Enter the vehicle to identify it."
        end
        if not enabled then return end
        waitTime -= dt
        if waitTime > 0 then return end
        waitTime = 0.3
        if not vise.native.available() then
            current, last, hint = nil, nil, "Waiting for offline game."
            return
        end
        local success, key = pcall(readModel)
        if not success then
            current, last, hint = nil, nil, "Could not read the model. Check VISE."
            return
        end
        current = key and models[key] or nil
        if current then
            if current~=last then
                vise.log("[VCRB 2.6 ID] " .. current[1] .. " | identity only | visual check pending")
            end
            last = current
        elseif key then
            last, hint = nil, "Outside the 168-model list: " .. key
        elseif not last then
            hint = "Enter the vehicle to identify it."
        end
    end)
    local function text(y, s, r, g, b)
        vise.ui.draw_text(27,y+1,s,0,0,0,0.98)
        vise.ui.draw_text(26,y,s,r,g,b,1)
    end
    vise.ui.on_hud(function()
        if not enabled then return end
        text(32,"VCRB 2.6   |   MODEL ID ONLY   |   Shift+F7 to hide",0.48,1,0.86)
        if last then
            text(55,(if current then "In use: " else "Last vehicle: ") .. last[1] .. "  /  " .. last[2],1,1,1)
            text(78,"Inspect: " .. last[3],1,0.92,0.64)
        else
            text(55,hint,1,1,1)
        end
    end)
    vise.log("[VCRB 2.6 ID] Ready. Press Shift+F7 in offline free roam.")
end
local hudReady = pcall(addInspector)
if not hudReady then log("Optional inspection display unavailable.") end
