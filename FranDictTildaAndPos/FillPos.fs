namespace FranDictTildaAndPos

open System.Text.RegularExpressions

type PosTagDb =      
    |None              =  0  
    |Noun              =  1  
    |Adjective         =  2  
    |Verb              =  3  
    |Adverb            =  4  
    |Numeral           =  5  
    |Participle        =  6  
    |Transgressive     =  7  
    |Pronoun           =  8  
    |Preposition       =  9  
    |Conjunction       =  10 
    |Particle          =  11 
    |Interjection      =  12 
    |Predicative       =  13 
    |Parenthesis       =  14 

type TestPos =
    {
        Pos :PosTagDb
        Index :int
    }


module FillPos =

    let posNounRegexp = Regex("^.*?<em>([n|m|f|]|pl)(.*?)</em>")
    let posVerbRegexp = Regex("^.*?<em>(ipf|pf)(.*?)</em>")
    let posAdjectiveRegexp = Regex("^.*?<em>(adj.*?)</em>")
    let posAdverbRegexp = Regex("^.*?<em>(adv|compar)(.*?)</em>")
    let posPredicativeRegexp = Regex("^.*?<em>(préd.*?)</em>")
    let posInterjectionRegexp = Regex("^.*?<em>(interj.*?)</em>")
    let posPrepositionRegexp = Regex("^.*?<em>(prép.*?)</em>")
    let posParticleRegexp = Regex("^.*?<em>(part.*?)</em>")
    let posPronounRegexp = Regex("^.*?<em>(pron.*?)</em>")
    let posConjunctionRegexp = Regex("^.*?<em>(conj.*?)</em>")
    let posNoneRegexp = Regex("^.*?<em>(.*?)</em>")
    
    let testArr = [|
                    posNounRegexp,PosTagDb.Noun;
                    posVerbRegexp,PosTagDb.Verb;
                    posAdjectiveRegexp,PosTagDb.Adjective;
                    posAdverbRegexp,PosTagDb.Adverb;
                    posPredicativeRegexp,PosTagDb.Predicative;
                    posInterjectionRegexp,PosTagDb.Interjection;
                    posPrepositionRegexp,PosTagDb.Preposition                    
                    posParticleRegexp,PosTagDb.Particle;
                    posPronounRegexp,PosTagDb.Pronoun;
                    posConjunctionRegexp,PosTagDb.Conjunction;
                    //posNoneRegexp,PosTagDb.None
                    |]
    let testOnePos (parStr :string) (r :Regex) (p :PosTagDb) =
        let m = r.Match(parStr)
        if m.Success then
            let tp :TestPos =
               {
                   Pos = p
                   Index = m.Groups[1].Index
               }
            Some tp
        else
            None

    let testAllPos (parStr :string) =
        let res = 
            testArr 
            |> Array.map (fun r -> testOnePos parStr (fst r) (snd r)) 
            |> Array.choose id
        res 
    let checkPosTag (parStr :string) :PosTagDb =
        let r = testAllPos parStr
        if r.Length = 0 then
            PosTagDb.None
        else
            let r1 = 
                r 
                |> Array.minBy (fun x -> x.Index)
                |> fun x -> x.Pos
            r1

