using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using KanaFlick.Library.Mock;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace KanaFlick.Testing
{
    public class CpmRecordServiceTests
    {
        [Fact]
        public async Task StoreCpmRecordAsync_ShouldReturnNewTopRecord_WhenNewHighRecord()
        {
            // Arrange
            IPreferencesService preferencesService = new MockPreferencesService();
            var service = new MockCpmRecordService(preferencesService);
            double newHighRecord = 150.0;

            // Act
            var result = await service.StoreCpmRecordAsync(newHighRecord);

            // Assert
            Assert.Equal("New Top Record!!!\n", result);
        }

        [Fact]
        public async Task StoreCpmRecordAsync_ShouldReturnMadeTheBoard_WhenRecordIsInTopThree()
        {
            // Arrange
            IPreferencesService preferencesService = new MockPreferencesService();
            var service = new MockCpmRecordService(preferencesService);
            double record1 = 100.0;
            double record2 = 110.0;
            double newRecord = 105.0;

            await service.StoreCpmRecordAsync(record1);
            await service.StoreCpmRecordAsync(record2);

            // Act
            var result = await service.StoreCpmRecordAsync(newRecord);

            // Assert
            Assert.Equal("You made the board!\n", result);
        }

        [Fact]
        public async Task StoreCpmRecordAsync_ShouldReturnKeepTrying_WhenNotMadeTheBoard()
        {
            // Arrange
            IPreferencesService preferencesService = new MockPreferencesService();
            var service = new MockCpmRecordService(preferencesService);

            // Act
            var records = new List<CpmRecord>
        {
            new CpmRecord { Cpm = 90, Date = DateTime.Now },
            new CpmRecord { Cpm = 80, Date = DateTime.Now },
            new CpmRecord { Cpm = 70, Date = DateTime.Now }
        };
            preferencesService.Set("CpmRecords", JsonConvert.SerializeObject(records));

            var result = await service.StoreCpmRecordAsync(65);

            // Assert
            Assert.Equal("Keep Trying!\n", result);
        }
    }
}