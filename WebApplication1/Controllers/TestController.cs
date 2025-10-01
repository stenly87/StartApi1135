using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public bool GetRandomValue()
        { 
            Random random = new Random();
            //return random.Next().ToString();
            return true;
        }

        [HttpGet("ComplexValue")]
        public TestData GetRandomTestData()
        {
            return new TestData ();
        }

        //https://localhost:7191/api/Test/ComplexValue2/132
        [HttpGet("ComplexValue/{index}")]
        public TestData GetRandomTestData(int index)
        {
            return new TestData { ValueInt = index };
        }

        //https://localhost:7191/api/Test/ComplexValue2?str=sada&index=132
        [HttpGet("ComplexValue2")]
        public TestData GetRandomTestData2(string str, int index)
        {
            return new TestData { ValueString = str, ValueInt = index };
        }
        //https://localhost:7191/api/Test/ComplexValue3
        // теперь клиент должен передать json

        [HttpPost("ComplexValue3")]
        public TestData GetRandomTestData2(TestData testData)
        {
            testData.ValueString += " смотрено";
            testData.ValueInt++;
            return testData;
        }
        //https://localhost:7191/api/Test/ComplexValue4?str=sada&index=132
        // плюс json
        [HttpPost("ComplexValue4")]
        public TestData GetRandomTestData2(string str, int index, TestData testData)
        {
            testData.ValueString += str + " смотрено";
            testData.ValueInt+= index;
            return testData;
        }
        //https://localhost:7191/api/Test/SimpeValueJson
        // плюс строка в json
        [HttpPost("SimpeValueJson")]
        public TestData GetRandomTestData2([FromBody] string str)
        {
            return new TestData { ValueString = str, ValueInt = -1 };
        }
    }
}
