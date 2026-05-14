using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ContractManager.Helpers
{
    public static class ContractPrinter
    {
        public static void PrintContract(int contractId)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string query = @"
                    SELECT д.Номер, д.Дата_заключения, д.Оклад, д.Дата_начала, д.Дата_окончания,
                           с.Фамилия, с.Имя, с.Отчество, с.Табельный_номер
                    FROM Договоры д
                    INNER JOIN Сотрудники с ON д.Сотрудник_Id = с.Id
                    WHERE д.Id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", contractId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string template = @"
ТРУДОВОЙ ДОГОВОР № {Номер}

г. __________________                 ""{ДатаЗаключения}""

__________________________________, именуемый в дальнейшем ""Работодатель"", с одной стороны, и гражданин(ка) {Фамилия} {Имя} {Отчество}, именуемый(ая) в дальнейшем ""Работник"", с другой стороны, заключили настоящий договор о нижеследующем:

1. Работник принимается на работу в должности __________________.

2. Дата начала работы: {ДатаНачала}.

3. Срок договора: {ДатаОкончания}.

4. Работнику устанавливается оклад в размере {Оклад} рублей.

5. Табельный номер работника: {ТабельныйНомер}.

Подписи сторон:

Работодатель: __________________
Работник: __________________
";
                            template = template.Replace("{Номер}", reader["Номер"].ToString());
                            template = template.Replace("{ДатаЗаключения}", Convert.ToDateTime(reader["Дата_заключения"]).ToShortDateString());
                            template = template.Replace("{Фамилия}", reader["Фамилия"].ToString());
                            template = template.Replace("{Имя}", reader["Имя"].ToString());
                            template = template.Replace("{Отчество}", reader["Отчество"]?.ToString() ?? "");
                            template = template.Replace("{Оклад}", reader["Оклад"].ToString());
                            template = template.Replace("{ДатаНачала}", Convert.ToDateTime(reader["Дата_начала"]).ToShortDateString());
                            template = template.Replace("{ДатаОкончания}", reader["Дата_окончания"] == DBNull.Value ? "бессрочно" : Convert.ToDateTime(reader["Дата_окончания"]).ToShortDateString());
                            template = template.Replace("{ТабельныйНомер}", reader["Табельный_номер"].ToString());

                            string path = Path.Combine(Path.GetTempPath(), $"Договор_{reader["Номер"]}.doc");
                            File.WriteAllText(path, template, Encoding.UTF8);
                            System.Diagnostics.Process.Start(path);
                        }
                    }
                }
            }
        }
    }
}