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


module FillPos =

    let posNounRegexp = Regex("^.*?<em>([n|m|f|]|pl)(.*?)</em>");
    let posVerbRegexp = Regex("^.*?<em>(ipf|pf)(.*?)</em>");
    let posAdjectiveRegexp = Regex("^.*?<em>(adj.*?)</em>");
    let posAdverbRegexp = Regex("^.*?<em>(adv|compar)(.*?)</em>");
    let posPredicativeRegexp = Regex("^.*?<em>(préd.*?)</em>");
    let posInterjectionRegexp = Regex("^.*?<em>(interj.*?)</em>");
    let posPrepositionRegexp = Regex("^.*?<em>(prép.*?)</em>");
    let posParticleRegexp = Regex("^.*?<em>(part.*?)</em>");
    let posPronounRegexp = Regex("^.*?<em>(pron.*?)</em>");
    let posConjunctionRegexp = Regex("^.*?<em>(conj.*?)</em>");
    let posNoneRegexp = Regex("^.*?<em>(.*?)</em>");
        
   
    let checkPosTag (parStr :string) :PosTagDb =
        let mutable res = PosTagDb.None
        if posNounRegexp.IsMatch(parStr) then
            res <- PosTagDb.Noun
        else if posVerbRegexp.IsMatch(parStr) then
            res <- PosTagDb.Verb
        else if posAdjectiveRegexp.IsMatch(parStr) then
            res <- PosTagDb.Adjective
        else if posAdverbRegexp.IsMatch(parStr) then
            res <- PosTagDb.Adverb
        else if posPredicativeRegexp.IsMatch(parStr) then
            res <- PosTagDb.Predicative
        else if posInterjectionRegexp.IsMatch(parStr) then
            res <- PosTagDb.Interjection
        else if posPrepositionRegexp.IsMatch(parStr) then
            res <- PosTagDb.Preposition
        else if posParticleRegexp.IsMatch(parStr) then
            res <- PosTagDb.Particle
        else if posPronounRegexp.IsMatch(parStr) then
            res <- PosTagDb.Pronoun
        else if posConjunctionRegexp.IsMatch(parStr) then
            res <- PosTagDb.Conjunction
        else if posNoneRegexp.IsMatch(parStr) then
            res <- PosTagDb.None
        let r = res
        r
    


