using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Services
{
    public class TicketPrinterService
    {
        private string _printerName = "GTP801";
        private int _maxRetries = 3;
        private Queue<PrintJob> _printQueue = new Queue<PrintJob>();
        private bool _isPrinting = false;

        public event EventHandler<string>? OnPrintStatusChanged;

        private class PrintJob
        {
            public string EmployeeId { get; set; } = string.Empty;
            public DateTime CheckTime { get; set; }
            public CheckType CheckType { get; set; }
            public int RetryCount { get; set; } = 0;
        }

        public TicketPrinterService(string printerName = "GTP801", int maxRetries = 3)
        {
            _printerName = printerName;
            _maxRetries = maxRetries;
        }

        /// <summary>
        /// Imprime un ticket minimalista (2-3 líneas)
        /// </summary>
        public async Task<bool> PrintMinimalTicketAsync(string employeeId, DateTime checkTime, CheckType checkType)
        {
            try
            {
                // Agregar a la cola
                var job = new PrintJob
                {
                    EmployeeId = employeeId,
                    CheckTime = checkTime,
                    CheckType = checkType
                };

                _printQueue.Enqueue(job);

                // Procesar cola si no está imprimiendo
                if (!_isPrinting)
                {
                    await ProcessPrintQueueAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                OnPrintStatusChanged?.Invoke(this, $"Error al encolar ticket: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Procesa la cola de impresión
        /// </summary>
        private async Task ProcessPrintQueueAsync()
        {
            _isPrinting = true;

            while (_printQueue.Count > 0)
            {
                var job = _printQueue.Dequeue();
                bool success = false;

                for (int i = 0; i <= _maxRetries && !success; i++)
                {
                    success = await PrintJobAsync(job);

                    if (!success && i < _maxRetries)
                    {
                        OnPrintStatusChanged?.Invoke(this, $"Reintentando impresión ({i + 1}/{_maxRetries})...");
                        await Task.Delay(1000); // Esperar 1 segundo antes de reintentar
                    }
                }

                if (!success)
                {
                    OnPrintStatusChanged?.Invoke(this, $"Fallo al imprimir ticket para empleado {job.EmployeeId}");
                }
            }

            _isPrinting = false;
        }

        /// <summary>
        /// Imprime un trabajo individual
        /// </summary>
        private async Task<bool> PrintJobAsync(PrintJob job)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Verificar si la impresora existe
                    if (!CheckPrinterExists(_printerName))
                    {
                        OnPrintStatusChanged?.Invoke(this, $"Impresora '{_printerName}' no encontrada");
                        return false;
                    }

                    // Verificar estado de la impresora
                    if (!CheckPrinterStatus(_printerName))
                    {
                        OnPrintStatusChanged?.Invoke(this, "Impresora no está lista");
                        return false;
                    }

                    // Método 1: Usar PrintDocument (Windows Forms estándar)
                    return PrintUsingPrintDocument(job);
                }
                catch (Exception ex)
                {
                    OnPrintStatusChanged?.Invoke(this, $"Error al imprimir: {ex.Message}");
                    return false;
                }
            });
        }

        /// <summary>
        /// Imprime usando PrintDocument (método estándar de Windows Forms)
        /// </summary>
        private bool PrintUsingPrintDocument(PrintJob job)
        {
            try
            {
                using (var printDoc = new PrintDocument())
                {
                    printDoc.PrinterSettings.PrinterName = _printerName;

                    // Configurar página para papel térmico de 80mm
                    printDoc.DefaultPageSettings.PaperSize = new PaperSize("Custom", 315, 200); // 80mm ancho, altura mínima

                    // Evento de impresión
                    printDoc.PrintPage += (sender, e) =>
                    {
                        if (e.Graphics == null) return;

                        // Fuente compacta
                        using (Font font = new Font("Consolas", 9, FontStyle.Regular))
                        {
                            float yPos = 5; // Mínimo margen superior

                            // Formato ultra-minimalista
                            // Línea 1: ID del empleado
                            string line1 = $"ID: {job.EmployeeId}";
                            e.Graphics.DrawString(line1, font, Brushes.Black, 10, yPos);
                            yPos += 20;

                            // Línea 2: Fecha y hora compacta
                            string line2 = job.CheckTime.ToString("dd/MM/yy HH:mm");
                            e.Graphics.DrawString(line2, font, Brushes.Black, 10, yPos);
                            yPos += 20;

                            // Línea 3 (opcional): Tipo
                            string checkTypeText = job.CheckType == CheckType.In ? "E" : "S";
                            e.Graphics.DrawString(checkTypeText, font, Brushes.Black, 10, yPos);
                        }
                    };

                    // Imprimir
                    printDoc.Print();

                    OnPrintStatusChanged?.Invoke(this, $"Ticket impreso para empleado {job.EmployeeId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                OnPrintStatusChanged?.Invoke(this, $"Error en PrintDocument: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Imprime usando comandos ESC/POS directos (alternativa para mayor control)
        /// </summary>
        private bool PrintUsingESCPOS(PrintJob job)
        {
            try
            {
                // Construir comandos ESC/POS
                List<byte> commandBytes = new List<byte>();

                // Inicializar impresora
                commandBytes.AddRange(new byte[] { 0x1B, 0x40 }); // ESC @ - Inicializar

                // Texto compacto (sin bold, sin double width)
                commandBytes.AddRange(new byte[] { 0x1B, 0x21, 0x00 }); // ESC ! 0 - Texto normal

                // Línea 1: ID
                string line1 = $"ID: {job.EmployeeId}\n";
                commandBytes.AddRange(System.Text.Encoding.ASCII.GetBytes(line1));

                // Línea 2: Fecha/Hora
                string line2 = $"{job.CheckTime:dd/MM/yy HH:mm}\n";
                commandBytes.AddRange(System.Text.Encoding.ASCII.GetBytes(line2));

                // Línea 3: Tipo
                string checkTypeText = job.CheckType == CheckType.In ? "E" : "S";
                commandBytes.AddRange(System.Text.Encoding.ASCII.GetBytes(checkTypeText + "\n"));

                // Corte parcial mínimo (sin avance excesivo)
                commandBytes.AddRange(new byte[] { 0x1D, 0x56, 0x42, 0x00 }); // GS V 66 0 - Corte parcial

                // Enviar a impresora
                return SendBytesToPrinter(_printerName, commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                OnPrintStatusChanged?.Invoke(this, $"Error en ESC/POS: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Envía bytes directamente a la impresora (P/Invoke)
        /// </summary>
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool StartDocPrinter(IntPtr hPrinter, int level, ref DOC_INFO_1 pDocInfo);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool WritePrinter(IntPtr hPrinter, byte[] pBytes, int dwCount, out int dwWritten);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct DOC_INFO_1
        {
            public string pDocName;
            public string pOutputFile;
            public string pDataType;
        }

        private bool SendBytesToPrinter(string printerName, byte[] bytes)
        {
            IntPtr hPrinter = IntPtr.Zero;
            bool success = false;

            try
            {
                // Abrir impresora
                if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                    return false;

                // Configurar documento
                DOC_INFO_1 docInfo = new DOC_INFO_1
                {
                    pDocName = "Attendance Ticket",
                    pOutputFile = null,
                    pDataType = "RAW"
                };

                // Iniciar documento
                if (!StartDocPrinter(hPrinter, 1, ref docInfo))
                    return false;

                // Iniciar página
                if (!StartPagePrinter(hPrinter))
                    return false;

                // Escribir datos
                int written = 0;
                success = WritePrinter(hPrinter, bytes, bytes.Length, out written);

                // Finalizar página y documento
                EndPagePrinter(hPrinter);
                EndDocPrinter(hPrinter);
            }
            finally
            {
                if (hPrinter != IntPtr.Zero)
                    ClosePrinter(hPrinter);
            }

            return success;
        }

        /// <summary>
        /// Verifica si la impresora existe
        /// </summary>
        private bool CheckPrinterExists(string printerName)
        {
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (printer.Equals(printerName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Verifica el estado de la impresora
        /// </summary>
        private bool CheckPrinterStatus(string printerName)
        {
            try
            {
                using (var settings = new PrinterSettings { PrinterName = printerName })
                {
                    return settings.IsValid;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene la lista de impresoras instaladas
        /// </summary>
        public static List<string> GetInstalledPrinters()
        {
            var printers = new List<string>();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                printers.Add(printer);
            }
            return printers;
        }

        /// <summary>
        /// Imprime un ticket de prueba
        /// </summary>
        public async Task<bool> PrintTestTicketAsync()
        {
            return await PrintMinimalTicketAsync("TEST", DateTime.Now, CheckType.In);
        }
    }
}
