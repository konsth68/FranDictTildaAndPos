namespace FranDictTildaAndPos

open FranDictTildaAndPos.FillPos
open FranDictTildaAndPos.FillTilda

module Test =
    let par = "<p><strong>шарово́й</strong> <em>adj</em> <strong>1.</strong> sphérique, de sphère <strong>2.</strong> en [forme de] boule; шарова́я опо́ра <em>tech</em> rotule <em>f</em> || шарова́я мо́лния éclair en boule, boule de feu <strong>3.</strong> <em>tech</em> à billes; шаровая ме́льница moulin à billes</p>"
    let TestCheckAccented() =
        
        let r1 = checkPosTag par

        printfn $"{r1}"
                
        FillTilda.createAccentedAndNoAccentedDict
        (*
        let r3 = FillTilda.testAccent "приве́т"
        let r4 = FillTilda.testAccent "привет"

        printf $"r1 = {r3} | r2 = {r4}\n"
        
        let s1 = FillTilda.clearAccent "приве́т"
        let s2 = FillTilda.clearAccent "привет"
        
        printf $"s1 = {s1} | s2 = {s2}\n"
        
        let r5 = FillTilda.testE "ёлка"
        let r6 = FillTilda.testE "елка"
        let r7 = FillTilda.testE "ёт"
        
        printf $"r1 = {r5} | r2 = {r7}\n"

        let s3 = FillTilda.clearVertLine "приве|т"
        let s4 = FillTilda.clearVertLine "при|вет"
        let s5 = FillTilda.clearVertLine "приве|т|"
        let s6 = FillTilda.clearVertLine "привет"
        
        printf $"s3 = {s3} | s4 = {s4} | s5 = {s5} | s6 = {s6}\n"
        
        let s7 = setAccent "привет"
        let s8 = setAccent "зараза"

        printf $"s7 = {s7} | s8 = {s8}\n"
                
        let s9 = FillPlaceholders "<p><strong>бапти́стский</strong> <em>adj relig</em> baptiste; &Tilde;ая о́бщина communauté baptiste</p>" "бапти́стск|ий" "бапти́стск"
        
        printf $"s9 = {s9}\n"
        *
        
        let r7 = FillTilda.testE "ёт"
        
        printf $"r7 = {r7}\n"
        
       
        
         
        for x in ExWords.Values do
            printfn $"{x}"
    *)