using C_Module3.Variants;

namespace C_Module3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            if (!File.Exists("conn.txt"))
                throw new FileNotFoundException("Файл conn.txt не знайдено.");

            string connStr = File.ReadAllText("conn.txt").Trim();

            using var db = new ClinicContext(connStr);
            Console.WriteLine(db.Database.CanConnect()
                ? "Підключення до БД успішне!"
                : "Не вдалося підключитися до БД.");
        }

        static void Task1(ClinicContext db, string specialty)
        {
            var result = db.Doctors
                .Where(d => d.Specialty == specialty)
                .GroupJoin(
                    db.Appointments,
                    d => d.Id,
                    a => a.DoctorId,
                    (d, appts) => new
                    {
                        d.Id,
                        d.Name,
                        d.Specialty,
                        PatientCount = appts.Select(a => a.PatientId).Distinct().Count()
                    }
                )
                .OrderByDescending(x => x.PatientCount)
                .ThenBy(x => x.Name)
                .ToList();

            foreach (var item in result)
                Console.WriteLine($"{item.Name} ({item.Specialty}) — пацієнтів: {item.PatientCount}");
        }
    }
}
