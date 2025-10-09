namespace FranDictTildaAndPos

open System
open System.Collections.Generic
open System.Linq
open System.Text.RegularExpressions
open HagenMorphDb



module FillTilda =
    
    let accented     = [|"а́"; "я́"; "у́"; "ю́"; "о́"; "е́"; "э́"; "и́"; "ы́"; "А́"; "Я́"; "У́"; "Ю́"; "О́"; "Е́"; "Э́"; "И́"|]
    let no_accented  = [|"а"; "я"; "у"; "ю"; "о"; "е"; "э"; "и"; "ы"; "А"; "Я"; "У"; "Ю"; "О"; "Е"; "Э"; "И"|]

    let mutable accentedDict :Dictionary<string,string> = null
    let mutable noAccentedDict :Dictionary<string,string> = null 
    //let mutable hagenMorph :HagenMorphService = HagenMorphService()    
    let Hms :IHagenMorphService = HagenMorphService()
                
    let spaceRegex = Regex(@"(&Tilde;)(\s)")    
    let spaceAndPunctuation = Regex(@"(&Tilde;)([\s\.,;:!\?\(\)\[\]«»—-])")
    let noSpaceRegex = Regex(@"(&Tilde;)(\S.*?|\p{L}+)\b")
    let firstVowelAccentRegex = Regex(@"(.*?)([аяуюоеэиыАЯУЮОЕЭИ])(.*?)\b")
    let countVowelAccentRegex = Regex("[аяуюоеэиыАЯУЮОЕЭИ]")
    
    let createAccentedAndNoAccentedDict =
        let accDict = Dictionary<string,string>()
        let noAccDict = Dictionary<string,string>()

        for i in [0..16] do
            accDict.Add(accented[i],no_accented[i])
            noAccDict.Add(no_accented[i],accented[i])

        accentedDict <- accDict
        noAccentedDict <- noAccDict 

    do
        createAccentedAndNoAccentedDict
    
    let replaceAt (i :int) (c :char) (s :string) =
        let arr = s.ToCharArray()
        arr[i] <- c
        string arr

    let clearAccent(str :string) =
        if String.IsNullOrEmpty str then
            str
        else
            let mutable s = str
            for i in [0..16] do
                s <- s.Replace(accented[i], no_accented[i])
            s

    let testAccent (str :string) =
        if String.IsNullOrEmpty str then
            false
        else
            accentedDict |> Seq.exists (fun x -> str.Contains(x.Key))   

    let testE (str :string) =
        if String.IsNullOrEmpty str then
            false
        else
            str.Contains("Ё") || str.Contains("ё")

    let testNVowel (str :string) :int =
        let m = countVowelAccentRegex.Matches(str)
        m.Count
        
    let clearVertLine (s :string) =
        if String.IsNullOrEmpty s then
            s
        else
            s.Replace("|","")
        
    let replaceMatchAccent(m :Match) =
        let s = m.Groups[2].Value        
        let r = $"{m.Groups[1].Value}{noAccentedDict[s]}{m.Groups[3].Value}"        
        r
    
    let setAccent (str :string) =
        let r = firstVowelAccentRegex.Replace(str,replaceMatchAccent)       
        r    
    
    let testAndClearAccent (str :string) =
        if testAccent str then
            clearAccent str
        else
            str
   
    let testAccentAllEqual (hmsq :WordInfo array) = 
       let l =
           hmsq
           |> Seq.map (fun x -> x.AccentPos)
           |> Seq.toList
           |> List.distinct
       ( l.Length = 1 )

    let getAccentWord (hmsq :WordInfo array) =
        let rb = testAccentAllEqual hmsq
        if rb  && hmsq.Count() > 0 then
            hmsq[0].Word
        else
            ""
            
            
    let setAccentWithMorph (baseStr :string) (endStr :string) (hms :IHagenMorphService)  =
        let word = $"{baseStr}{endStr}"
        let lsw = hms.GetWordInfos(word)
        let aw = getAccentWord (Seq.toArray lsw)
        aw
        
    let setAccentMorph (baseStr :string) (endStr :string) =
        let n = testNVowel baseStr
        if n = 1 then
            let s = setAccent baseStr
            $"{s}{endStr}"
        else            
            let s = setAccentWithMorph baseStr endStr Hms
            if String.IsNullOrEmpty s then
                TapLog.Logger.Information($"Need Morph = {baseStr}=={endStr}=={s}")
                $"{baseStr}{endStr}"
            else                
                TapLog.Logger.Information($"Need Morph = {baseStr}=={endStr}=={s}")
                s
                
    let setAccentOfNoAccent (baseStr  :string) (endStr :string) =
        let n = testNVowel endStr
        if n = 1 then
            let s = setAccent baseStr
            $"{s}{endStr}"
        else            
            $"{baseStr}{endStr}"
     
    let ReplaceMatchTildaSpaceOrPunctuation(m :Match,replPart :string,replWord :string) =
        $"{replWord}{m.Groups[2].Value}"    
    let ReplaceMatchTildaWithEnd(m :Match,replPart :string,replWord :string) =

        let rw = replWord.Split("|")
        
        let rwo,rwe = match rw.Length with
                        | 0 -> (false,false)
                        | 1 -> (testAccent rw[0],false)
                        | 2 -> (testAccent rw[0],testAccent rw[1])
                        | _ -> (false,false)
                
        let ba = testAccent m.Groups[2].Value
        
        //Ё в основе или в окнчании
        let bee = testE m.Groups[2].Value
        let beo = testE rw[0]
        
        if beo then
            $"{replPart}{testAndClearAccent m.Groups[2].Value}"
        elif bee then
            $"{testAndClearAccent replPart}{m.Groups[2].Value}"
        else
            let s = match rwo,rwe,ba with
                    |  true,      _, false   -> $"{replPart}{m.Groups[2].Value}"
                    |  true,      _, true    -> $"{clearAccent replPart}{m.Groups[2].Value}"                    
                    |  false,  true, true    -> $"{replPart}{m.Groups[2].Value}"
                    |  false,  true, false   -> $"{setAccentMorph replPart m.Groups[2].Value}"
                    |  false, false, true    -> $"{replPart}{m.Groups[2].Value}"
                    |  false, false, false   -> $"{setAccentOfNoAccent replPart m.Groups[2].Value}"                    
                    //|  _                     -> $"{replPart}{m.Groups[2].Value}"
            s       
                
    let FillPlaceholders (par :string) (replWord :string) (replPart :string) =
        if String.IsNullOrEmpty par then
            par
        else
            let fr = replWord |> clearVertLine 
            let pr = replPart |> clearVertLine
            
            //let s1 = spaceRegex.Replace(par,$"{fr}$2")
            let s1 = spaceAndPunctuation.Replace(par, (fun m -> ReplaceMatchTildaSpaceOrPunctuation( m,pr,fr)))
            
            let s2 = noSpaceRegex.Replace(s1, (fun m -> ReplaceMatchTildaWithEnd( m,pr,replWord))) 

            s2 


