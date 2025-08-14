open RocksDbSharp

[<EntryPoint>]
let main argv =
  let options = DbOptions().SetCreateIfMissing(true)

  use db = RocksDb.Open(options, "app_db")

  db.Put("k", "v")

  let v = db.Get("k")

  printfn $"%s{v}"

  db.Remove("k")

  0
