using AmazonOpensearch.Servers;

namespace AmazonOpensearch;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonOpenSearchServiceCapabilityApiOptions DefaultAmazonOpenSearchServiceCapabilityApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
}
