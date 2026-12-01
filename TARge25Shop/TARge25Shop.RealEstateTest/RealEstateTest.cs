using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;

namespace TARge25Shop.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //arrange

            RealEstateDto dto = new()
            {
                Area = 120.5,
                Location = "Test location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);

        }

        //testime detailAsync. Ei leia andmebaasist ülesse ankeeti.

        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsNotEqual()
        {
            //arrange
            /*RealEstateDto dto = MockRealEstateData();
            RealEstateDto wrongData = MockRealEstateDataWithGuid

            Guid guid = Guid.Parse("guid elment siin");*/
            var first = await Svc<RealEstateServices>().Create(MockRealEstateData());
            var second = await Svc<RealEstateServices>().Create(MockRealEstateData());

            //act
            
            var realResult = await Svc<IRealEstateServices>().DetailAsync((Guid)second.Id);

            //assert
            Assert.NotNull(realResult);
            Assert.NotEqual(first.Id, realResult.Id);
        }

        [Fact]
        public async Task Should_GetByIdRealEstate_WhenReturnsEqual()
        {
            //arrange
            var realEstate = await Svc<RealEstateServices>().Create(MockRealEstateData());
            var secondGuid = Guid.Parse("");

            //act
            var realResult = await Svc<RealEstateServices>().DetailAsync((Guid)realEstate.Id);

            //assert
            Assert.Equal(realEstate.Id, realResult.Id);
        }

        //teha Delete testimine ja Assert.Equal

        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenReturnIsEqual()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<RealEstateServices>().Create(dto);
            var delete = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id)
            //assert
            Assert.Equal(addRealEstate.Id, delete.Id);

        }

        //teha delete testimine nr 2 ja assert.NotEqual
        //Ei kustuta valet ankeeti

        [Fact]
        public async Task ShouldNot_DeleteByWrongIdRealEstate_WhenDidNotDeleteRealEstate()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto dto2 = MockRealEstateData2();

            //act
            var addRealEstate = await Svc<RealEstateServices>().Create(dto);
            var addRealEstate2 = await Svc<RealEstateServices>().Create(dto2);
            var delete = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id);
            var details1 = await Svc<RealEstateServices>().DetailAsync((Guid)dto.Id);
            var details2 = await Svc<RealEstateServices>().DetailAsync((Guid)dto2.Id);
            //assert
            Assert.NotEqual(addRealEstate2.Id, delete.Id);
            Assert.Null(details1);
            Assert.NotNull(details2);
        }

        [Fact]
        public async Task ShouldNot_CreateRealEstate_WhenAllDataIsNull()
        {
            //arrange, act
            var dto = await Svc<RealEstateServices>().Create(MockRealEstateDataBlank());

            Assert.Null(dto);
        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                //Id = Guid.Parse(),
                Area = 150.0,
                Location = "Sample Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                
                Area = 150.0,
                Location = "Sample Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateDataBlank()
        {
            return new RealEstateDto
            {

                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }


    }
}
