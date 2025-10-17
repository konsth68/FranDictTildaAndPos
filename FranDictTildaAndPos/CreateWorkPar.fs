namespace FranDictTildaAndPos

open FillPos
open FillTilda

module CreateWorkPar =

    let crateWorkParagraphs (par :Paragraph) =
        let workPar :WorkParagraph =
            {
                WorkParagraphId = par.ParagraphId
                WordKeyId       = par.WordKeyId
                Word            = par.Word
                DispWord        = par.ReplaceWordStr.Replace("|","")
                PosTag          = int (checkPosTag par.ParagraphStr)
                IndexPar        = par.IndexPar
                ParagraphStr    = FillPlaceholders par.ParagraphStr par.ReplaceWordStr par.ReplacePartStr
            }
        workPar
    
    let convertParagraphToWorkParagraph (par :Paragraph seq) =    
        par
        |> Seq.map (fun p -> crateWorkParagraphs p)
        |> Seq.toArray