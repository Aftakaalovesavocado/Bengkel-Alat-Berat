namespace BengkelAlatBerat.Tasks
{
    /// <summary>Jenis aksi yang dikenali step engine. Urutan enum bebas; makna datang dari data task.</summary>
    public enum TaskAction
    {
        None = 0,

        // Safety gate
        EngineOff,
        EngineOn,
        WaitCooldown,

        // Akses area
        OpenPanel,
        ClosePanel,

        // Persiapan
        PlaceDrainPan,
        DisconnectSensor,
        ReconnectSensor,

        // Fluid handling
        OpenDrainValve,
        CloseDrainValve,
        FillOil,
        CheckDipstick,

        // Filter handling
        UnscrewOld,
        CleanSeat,
        LubeSeal,
        InstallNew,
        PrimeFuel,
        SelectPart,

        // Verifikasi akhir
        RunEngineCheck,
    }
}
