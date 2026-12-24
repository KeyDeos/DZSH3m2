using System.Text.RegularExpressions;

namespace DZSH3m2;

    public class ForeignPassport
    {
        private string _number;
        private string _fullName;
        private DateTime _issueDate;
        private DateTime _expiryDate;
        private string _nationality;

        public ForeignPassport(string number, string fullName, DateTime issueDate,
                               DateTime expiryDate, string nationality)
        {
            Number = number;             // сеттеры сами проверяют корректность
            FullName = fullName;
            IssueDate = issueDate;
            ExpiryDate = expiryDate;
            Nationality = nationality;

            if (expiryDate <= issueDate)
                throw new ArgumentException("Дата окончания действия должна быть позже даты выдачи.");
            _expiryDate = expiryDate;
        }

        // Номер загранпаспорта РФ — 9 цифр
        public string Number
        {
            get => _number;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value.Trim(), @"^\d{9}$"))
                    throw new ArgumentException("Номер паспорта должен состоять ровно из 9 цифр.");
                _number = value.Trim();
            }
        }

        // ФИО — только буквы, пробелы и дефисы, не пустое
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value) ||
                    !Regex.IsMatch(value.Trim(), @"^[А-Яа-яЁёA-Za-z\- ]+$"))
                    throw new ArgumentException("ФИО не может быть пустым и должно содержать только буквы.");
                _fullName = value.Trim();
            }
        }

        // Дата выдачи — не в будущем и не раньше 1900 года
        public DateTime IssueDate
        {
            get => _issueDate;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Дата выдачи не может быть в будущем.");
                if (value.Year < 1900)
                    throw new ArgumentException("Дата выдачи не может быть раньше 1900 года.");
                _issueDate = value;
            }
        }

        public DateTime ExpiryDate
        {
            get => _expiryDate;
            set
            {
                if (value <= _issueDate)
                    throw new ArgumentException("Дата окончания действия должна быть позже даты выдачи.");
                _expiryDate = value;
            }
        }

        public string Nationality
        {
            get => _nationality;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Гражданство не может быть пустым.");
                _nationality = value.Trim();
            }
        }

        public override string ToString() =>
            $"Заграничный паспорт № {Number}\n" +
            $"  Владелец:     {FullName}\n" +
            $"  Гражданство:  {Nationality}\n" +
            $"  Выдан:        {IssueDate:dd.MM.yyyy}\n" +
            $"  Действует до: {ExpiryDate:dd.MM.yyyy}";
    }

    public static class ForeignPassportDemo
    {
        public static void Run()
        {
            Console.WriteLine();

            // Корректный паспорт
            try
            {
                var passport = new ForeignPassport(
                    "751234567",
                    "Иванов Иван Иванович",
                    new DateTime(2022, 5, 10),
                    new DateTime(2032, 5, 10),
                    "Российская Федерация");
                Console.WriteLine(passport);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            // Демонстрация неверных значений — каждое даёт исключение
            TryCreate("12345", "Иванов Иван", new DateTime(2022, 5, 10), new DateTime(2032, 5, 10), "РФ");
            TryCreate("751234567", "", new DateTime(2022, 5, 10), new DateTime(2032, 5, 10), "РФ");
            TryCreate("751234567", "Иванов Иван", DateTime.Now.AddDays(1), new DateTime(2032, 5, 10), "РФ");
        }

        private static void TryCreate(string number, string fio, DateTime issue, DateTime expiry, string nat)
        {
            try
            {
                new ForeignPassport(number, fio, issue, expiry, nat);
                Console.WriteLine("Паспорт создан (не ожидали этого).");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Отклонено («{number}», «{fio}»): {ex.Message}");
            }
        }
    }
