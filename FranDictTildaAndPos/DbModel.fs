namespace FranDictTildaAndPos

open DapperDb

[<CLIMutable>]
type Paragraph =
    {
        ParagraphId   :int64
        WordKeyId     :int64 
        Word          :string
        IndexPar       :int
        ParagraphStr   :string
        ReplacePartStr :string
        ReplaceWordStr :string    
    }

type WorkParagraph =
    {
        WorkParagraphId :int64
        WordKeyId       :int64 
        Word            :string
        DispWord        :string
        PosTag          :int
        IndexPar        :int
        ParagraphStr    :string       
    }
        
module DbModel =

    let mutable Db = null
    
    let initDbModel (db :DapperDbObj) =
        Db <- db    
        ()
    
    //Paragraph-----------------------------------------------------------------------------------------------------
    let parGetAllStrSql =
        "SELECT ParagraphId,WordKeyId,Word,IndexPar,ParagraphStr,ReplacePartStr,ReplaceWordStr FROM Paragraph"
    
    let getAllPar() :Paragraph seq =
        let r = Db.QueryManyDapper<Paragraph> parGetAllStrSql
        checkSeqOption r
    
    //WorkParagraph-----------------------------------------------------------------------------------------------------`
    let workParInsertStrSql (wp :WorkParagraph) :string =
        $"INSERT INTO WorkParagraph (WorkParagraphId,WordKeyId,Word,DispWord,PosTag,IndexPar,ParagraphStr) VALUES 
           ( {wp.WorkParagraphId},{wp.WordKeyId},\'{wp.Word}\',\'{wp.DispWord}\',{wp.PosTag},{wp.IndexPar},\'{wp.ParagraphStr}\')"
    
    let insertWorkPar (wp :WorkParagraph) :int =
        let sql = workParInsertStrSql wp
        let r = Db.ExecuteDapper sql
        r