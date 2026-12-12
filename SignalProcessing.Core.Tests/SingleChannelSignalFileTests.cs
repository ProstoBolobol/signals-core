using System;
using System.IO;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalFileTests
    {
        // Проверка записи сигнала в файл и последующего чтения
        [Fact]
        public void Test14()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                float[] data = { 0.5f, -1.25f, 3f, 0.1f };
                SingleChannelSignal signal =
                    new SingleChannelSignal(data, 250f);

                SingleChannelSignalWriter.Write(signal, filePath);

                SingleChannelSignal result =
                    SingleChannelSignalReader.Read(filePath);

                Assert.Equal(250f, result.Frequency);
                AssertSignal.Equal(data, result.Data);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // Проверка записи чисел с точкой при русской культуре
        [Fact]
        public void Test15()
        {
            var oldCulture = System.Globalization.CultureInfo.CurrentCulture;

            try
            {
                System.Globalization.CultureInfo.CurrentCulture =
                    new System.Globalization.CultureInfo("ru-RU");

                string filePath = Path.GetTempFileName();

                try
                {
                    float[] data = { 0.5f, -1.25f, 3f };
                    SingleChannelSignal signal =
                        new SingleChannelSignal(data, 250f);

                    SingleChannelSignalWriter.Write(signal, filePath);

                    string[] lines = File.ReadAllLines(filePath);

                    Assert.Equal(
                        new[] { "250", "0.5", "-1.25", "3" },
                        lines);
                }
                finally
                {
                    File.Delete(filePath);
                }
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = oldCulture;
            }
        }

        // Проверка чтения чисел с точкой при русской культуре
        [Fact]
        public void Test16()
        {
            var oldCulture = System.Globalization.CultureInfo.CurrentCulture;

            try
            {
                System.Globalization.CultureInfo.CurrentCulture =
                    new System.Globalization.CultureInfo("ru-RU");

                string filePath = Path.GetTempFileName();

                try
                {
                    File.WriteAllLines(
                        filePath,
                        new[] { "100", "0.5", "-1.5" });

                    SingleChannelSignal result =
                        SingleChannelSignalReader.Read(filePath);

                    Assert.Equal(100f, result.Frequency);
                    AssertSignal.Equal(new[] { 0.5f, -1.5f }, result.Data);
                }
                finally
                {
                    File.Delete(filePath);
                }
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = oldCulture;
            }
        }

        // Проверка ошибки, если в файле отсутствуют отсчёты сигнала
        [Fact]
        public void Test17()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(filePath, new[] { "100" });

                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(filePath));
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // Проверка ошибки при чтении пустого файла
        [Fact]
        public void Test18()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                File.WriteAllText(filePath, "");

                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(filePath));
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // Проверка ошибки при чтении некорректного значения
        [Fact]
        public void Test19()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(
                    filePath,
                    new[] { "100", "0.5", "abc" });

                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(filePath));
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // Проверка ошибки при нулевой или отрицательной частоте
        [Theory]
        [InlineData("0")]
        [InlineData("-100")]
        public void Test20(string frequency)
        {
            string filePath = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(
                    filePath,
                    new[] { frequency, "0.5", "1.5" });

                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(filePath));
            }
            finally
            {
                File.Delete(filePath);
            }
        }
    }
}