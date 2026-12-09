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
            
            Console.WriteLine("==========");
            Task1(db, "невролог");
            Console.WriteLine("==========");
            Task2(db, 1996);
            Console.WriteLine("==========");
            Task3(db);
            Console.WriteLine("==========");
            Task5(db);
            Console.WriteLine("==========");
            Task6(db);
            Console.WriteLine("==========");
            Task7(db, "терапевт", "хірург", "офтальмолог");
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

        static void Task2(ClinicContext db, short yearAfter)
        {
            var result = db.Patients
                .Where(p => p.BirthYear > yearAfter)
                .GroupJoin(
                    db.Appointments,
                    p => p.Id,
                    a => a.PatientId,
                    (p, appts) => new
                    {
                        p.Name,
                        VisitsCount = appts.Count()
                    }
                )
                .ToDictionary(x => x.Name, x => x.VisitsCount);

            foreach (var kv in result)
                Console.WriteLine($"{kv.Key}: {kv.Value} візитів");
        }

        static void Task3(ClinicContext db)
        {
            var result = db.Doctors
                .GroupJoin(
                    db.Appointments,
                    d => d.Id,
                    a => a.DoctorId,
                    (d, appts) => new
                    {
                        d.Id,
                        d.Name,
                        SumCost = appts.Sum(a => a.Cost) ?? 0m,
                        AvgCost = appts.Average(a => a.Cost),
                        MinCost = appts.Min(a => a.Cost),
                        MaxCost = appts.Max(a => a.Cost)
                    }
                )
                .ToList();

            foreach (var item in result)
                Console.WriteLine($"{item.Name}: сума={item.SumCost}, сер={item.AvgCost?.ToString("F2") ?? "—"}, мін={item.MinCost?.ToString() ?? "—"}, макс={item.MaxCost?.ToString() ?? "—"}");
        }

        static void Task5(ClinicContext db)
        {
            var result = db.Patients
                .GroupJoin(
                    db.Appointments,
                    p => p.Id,
                    a => a.PatientId,
                    (p, appts) => new
                    {
                        p.Id,
                        p.Name,
                        FirstVisit = appts.Min(a => (DateTime?)a.AppointmentDate),
                        LastVisit = appts.Max(a => (DateTime?)a.AppointmentDate)
                    }
                )
                .ToList();

            foreach (var item in result)
                Console.WriteLine($"{item.Name}: перший={item.FirstVisit?.ToString("yyyy-MM-dd HH:mm") ?? "—"}, останній={item.LastVisit?.ToString("yyyy-MM-dd HH:mm") ?? "—"}");
        }

        static void Task6(ClinicContext db)
        {
            var result = db.Appointments
                .GroupBy(a => new { a.AppointmentDate.Year, a.AppointmentDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    AppointmentsCount = g.Count(),
                    TotalCost = g.Sum(a => a.Cost) ?? 0m
                })
                .OrderByDescending(x => x.TotalCost)
                .ToList();

            foreach (var item in result)
                Console.WriteLine($"{item.Year}-{item.Month:D2}: прийомів={item.AppointmentsCount}, сума={item.TotalCost:F2}");
        }

        static void Task7(ClinicContext db, string spec1, string spec2, string excludedSpec)
        {
            var result = (from a in db.Appointments
                          join d in db.Doctors on a.DoctorId equals d.Id
                          join p in db.Patients on a.PatientId equals p.Id
                          select new { p.Id, p.Name, d.Specialty })
                         .ToList()
                         .GroupBy(x => new { x.Id, x.Name })
                         .Where(g => g.Any(x => x.Specialty == spec1)
                                  && g.Any(x => x.Specialty == spec2)
                                  && !g.Any(x => x.Specialty == excludedSpec))
                         .Select(g => new { g.Key.Id, g.Key.Name })
                         .ToList();

            foreach (var p in result)
                Console.WriteLine($"{p.Id}: {p.Name}");
        }
    }
}
