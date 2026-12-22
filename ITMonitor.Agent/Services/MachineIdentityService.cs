namespace ITMonitor.Agent.Services;

public class MachineIdentityService
{
    private readonly string _identityDirectory;
    private readonly string _identityFile;

    public MachineIdentityService()
    {
        // Diretório compartilhado para aplicações no Windows.
        _identityDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.CommonApplicationData
            ),
            "ITMonitor"
        );

        _identityFile = Path.Combine(
            _identityDirectory,
            "machine-id.txt"
        );
    }

    public string GetOrCreateMachineId()
    {
        Directory.CreateDirectory(_identityDirectory);

        // Se já existe um identificador, reutiliza.
        if (File.Exists(_identityFile))
        {
            string existingId = File.ReadAllText(_identityFile).Trim();

            if (!Guid.TryParse(existingId, out Guid parsedId))
            {
                throw new InvalidDataException(
                    "O identificador da máquina está inválido."
                );
            }

            return parsedId.ToString();
        }

        // Gera um novo identificador.
        string newId = Guid.NewGuid().ToString();

        // Cria o arquivo sem sobrescrever um existente.
        try
        {
            using var stream = new FileStream(
                _identityFile,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None
            );

            using var writer = new StreamWriter(stream);

            writer.Write(newId);

            return newId;
        }
        catch (IOException) when (File.Exists(_identityFile))
        {
            // Outra execução pode ter criado o arquivo simultaneamente.
            string existingId = File.ReadAllText(_identityFile).Trim();

            if (!Guid.TryParse(existingId, out Guid parsedId))
            {
                throw new InvalidDataException(
                    "O identificador da máquina está inválido."
                );
            }

            return parsedId.ToString();
        }
    }
}