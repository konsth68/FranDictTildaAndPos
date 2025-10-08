namespace FranDictTildaAndPos

open Serilog

[<RequireQualifiedAccess>]
module TapLog =

    let loggerConfig =
        LoggerConfiguration().MinimumLevel.Debug().WriteTo.File(".\FranDictTildaAndPos.log").CreateLogger()


    let Logger = loggerConfig
