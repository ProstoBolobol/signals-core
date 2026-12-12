using SignalProcessing.Core;
using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        // Проверка сложения сигналов разной длины
        [Fact]
        public void Test21()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(
                    new float[] { 1, 2, 3 }, 100),

                new SingleChannelSignal(
                    new float[] { 10, 20 }, 100)
            };

            SingleChannelSignal result =
                SignalOperations.Sum(signals);

            AssertSignal.Equal(
                new float[] { 11, 22, 3 },
                result.Data);
        }
        // Проверка объединения сигналов по порядку
        [Fact]
        public void Test22()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3, 4 }, 100)
            };

            SingleChannelSignal result =
                SignalOperations.Concat(signals);

            AssertSignal.Equal(
                new float[] { 1, 2, 3, 4 },
                result.Data);
        }

        // Проверка ошибки при сложении сигналов с разными частотами
        [Fact]
        public void Test23()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3, 4 }, 200)
            };

            Assert.Throws<ArgumentException>(
                () => SignalOperations.Sum(signals));
        }
        // Проверка ошибки при объединении сигналов с разными частотами
        [Fact]
        public void Test24()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3, 4 }, 200)
            };

            Assert.Throws<ArgumentException>(
                () => SignalOperations.Concat(signals));
        }

        // Проверка ошибки при сложечёнии пустого списка сигналов
        [Fact]
        public void Test25()
        {
            Assert.Throws<ArgumentException>(
                () => SignalOperations.Sum(
                    new SingleChannelSignal[0]));
        }

        // Проверка ошибки при объединении пустого списка сигналов
        [Fact]
        public void Test26()
        {
            Assert.Throws<ArgumentException>(
                () => SignalOperations.Concat(
                    new SingleChannelSignal[0]));
        }

        // Проверка ошибки при передаче null вместо списка для сложения
        [Fact]
        public void Test27()
        {
            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Sum(null));
        }

        // Проверка ошибки при передаче null вместо списка для объединения
        [Fact]
        public void Test28()
        {
            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Concat(null));
        }

        // Проверка ошибки, если один из сигналов равен null
        [Fact]
        public void Test29()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(new float[] { 1, 2 }, 100),
                null
            };

            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Sum(signals));
        }

        // Проверка ошибки, если один из сигналов равен null при объединении
        [Fact]
        public void Test30()
        {
            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(new float[] { 1, 2 }, 100),
                null
            };

            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Concat(signals));
        }

        // Проверка, что сложение не изменяет исходные сигналы
        [Fact]
        public void Test31()
        {
            float[] firstData = { 1, 2, 3 };
            float[] secondData = { 10, 20 };

            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(firstData, 100),
                new SingleChannelSignal(secondData, 100)
            };

            SignalOperations.Sum(signals);

            AssertSignal.Equal(
                new float[] { 1, 2, 3 },
                firstData);

            AssertSignal.Equal(
                new float[] { 10, 20 },
                secondData);
        }

        // Проверка, что объединение не изменяет исходные сигналы
        [Fact]
        public void Test32()
        {
            float[] firstData = { 1, 2 };
            float[] secondData = { 3, 4 };

            SingleChannelSignal[] signals =
            {
                new SingleChannelSignal(firstData, 100),
                new SingleChannelSignal(secondData, 100)
            };

            SignalOperations.Concat(signals);

            AssertSignal.Equal(
                new float[] { 1, 2 },
                firstData);

            AssertSignal.Equal(
                new float[] { 3, 4 },
                secondData);
        }
    }
}