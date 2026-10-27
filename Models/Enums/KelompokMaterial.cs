namespace ProyekAkhir.Models.Enums;

// materials.kelompok: main | sub | non_stok
public enum KelompokMaterial
{
    Main,
    Sub,
    // Batu Kotor (draf 23): dijual lewat Timbangan, tidak masuk Main/Sub Stok, tanpa mutasi (BR-34)
    NonStok,
}
