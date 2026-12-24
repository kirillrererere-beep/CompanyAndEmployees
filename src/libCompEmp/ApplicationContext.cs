using System.Collections.ObjectModel;

namespace libCompEmp;

public class ApplicationContext : IDisposable
{
        public ObservableCollection<Company> Companies { get; set; } = new ObservableCollection<Company>();

    // Убраны статические поля companyID и customerID — они вызывали проблемы с состоянием между тестами
        public void Dispose()
        {
            // Освобождение ресурсов (сейчас нет)
        }
    }

