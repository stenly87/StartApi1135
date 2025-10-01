// See https://aka.ms/new-console-template for more information
using System.Net.Http.Json;
using WebApplication1.Models;

Console.WriteLine("нажми Enter");
Console.ReadLine();
HttpClient client = new HttpClient();
client.BaseAddress = new Uri("https://localhost:7191/api/");

var result = await client.GetAsync("Test");
Console.WriteLine(result.StatusCode);
//Console.WriteLine(await result.Content.ReadFromJsonAsync<string>());
Console.WriteLine(await result.Content.ReadAsStringAsync());


var result2 = await client.GetAsync("Test/ComplexValue");
Console.WriteLine(result2.StatusCode);
var data = await result2.Content.ReadFromJsonAsync<TestData>();
Console.WriteLine(data.ValueString);
Console.WriteLine(data.ValueInt);

Console.WriteLine("Введите индекс");
int.TryParse(Console.ReadLine(), out int a);
var result3 = await client.GetAsync("Test/ComplexValue/" + a);
var data1 = await result3.Content.ReadFromJsonAsync<TestData>();
Console.WriteLine(data1.ValueString);
Console.WriteLine(data1.ValueInt);

TestData send = new TestData { ValueInt = 1, ValueString = "☺" };
var result4 = await client.PostAsJsonAsync("Test/ComplexValue3", send);
var data2 = await result4.Content.ReadFromJsonAsync<TestData>();
Console.WriteLine(data2.ValueString);
Console.WriteLine(data2.ValueInt);


TestData send2 = new TestData { ValueInt = 1, ValueString = "☺" };
var result5 = await client.PostAsJsonAsync("Test/ComplexValue4?str=%20sada&index=132", send);
var data3 = await result5.Content.ReadFromJsonAsync<TestData>();
Console.WriteLine(data3.ValueString);
Console.WriteLine(data3.ValueInt);

var result6 = await client.PostAsJsonAsync("Test/SimpeValueJson", "Хочу эту строку в виде json");
var data4 = await result6.Content.ReadFromJsonAsync<TestData>();
Console.WriteLine(data4.ValueString);
Console.WriteLine(data4.ValueInt);

Console.ReadLine();