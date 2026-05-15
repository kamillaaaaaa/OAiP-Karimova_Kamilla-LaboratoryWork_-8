using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OAIP_Karimova_8LAB_4237
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Stack<string> _stack = new Stack<string>();
        public MainWindow()
        {
            InitializeComponent();
            HistoryList.Items.Add("Программа запущена. Введите команду.");
        }
        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            string cmd = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(cmd))
            {
                InputBox.Clear();
                return;
            }


            string command, argument = null;
            int spaceIdx = cmd.IndexOf(' ');
            if (spaceIdx > 0)
            {
                command = cmd.Substring(0, spaceIdx).ToLower();
                argument = cmd.Substring(spaceIdx + 1).Trim();
            }
            else
                command = cmd.ToLower();

            string resultMsg = "";

            try
            {
                switch (command)
                {
                    case "call":
                        if (string.IsNullOrEmpty(argument))
                            throw new Exception("не указано имя функции");
                        _stack.Push(argument);
                        resultMsg = $"call {argument} -> функция добавлена";
                        break;

                    case "return":
                        if (_stack.Count == 0)
                            throw new Exception("стек пуст, нечего завершать");
                        string func = _stack.Pop();
                        resultMsg = $"return -> завершена функция '{func}'";
                        break;

                    case "top":
                        if (_stack.Count == 0)
                            throw new Exception("стек пуст");
                        resultMsg = $"top -> текущая функция: {_stack.Peek()}";
                        break;

                    case "clear":
                        _stack.Clear();
                        resultMsg = "clear -> стек очищен";
                        break;

                    default:
                        throw new Exception("неизвестная команда");
                }
            }
            catch (Exception ex)
            {
                resultMsg = $"Ошибка: {ex.Message}";
            }

            UpdateStackDisplay();

            HistoryList.Items.Add($"> {cmd}   [{resultMsg}]");
            HistoryList.ScrollIntoView(HistoryList.Items[HistoryList.Items.Count - 1]);

            InputBox.Clear();
        }

        private void UpdateStackDisplay()
        {
            StackList.Items.Clear();
          
            foreach (var func in _stack)
                StackList.Items.Add(func);
        }
    }
}
    
        
