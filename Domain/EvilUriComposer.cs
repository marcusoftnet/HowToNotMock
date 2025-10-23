namespace HowToNotMock.Domain;

public class EvilUriComposer : IUriComposer
{
  public string ComposePicUri(string path)
      => throw new InvalidOperationException("IUriComposer is evil and should not be trusted.");
}