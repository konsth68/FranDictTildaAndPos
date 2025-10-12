namespace FranDictTildaAndPos

open DbModel
open CreateWorkPar
open DapperDb
open FranDictTildaAndPos.Test

module Program =

    [<EntryPoint>]
    let main argv =
        
        
        let db = DapperDbObj("Data Source=c:\\Users\\Konsth\\AppData\\Local\\FranDict\\FranDict.db;",false) 
        initDbModel db
        
        
        let par = getAllPar()
        let wPar = convertParagraphToWorkParagraph par
        
        for p in wPar do
            let i = insertWorkPar p
            printfn $"Inserted id = {i}\t{p.Word}"
        
        
        //TestCheckAccented()
        
        0 // return an integer exit code