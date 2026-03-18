class Program
{
    static void Main(string[] args)
    {
       var computer = new ComputerBuider()
            .SetCPU("Intel Core i9")
            .SetGPU("NVIDIA RTX 4090")
            .SetRAM(64)
            .SetStorage(2000)
            .SetFan("Cooler Master")
            .SetPowerSupply("750W")
            .SetMainboard("ASUS ROG")
            .SetOS("Windows 11 Pro")
            .Build();
    }
}
class ComputerBuider
{
    private readonly Computer _computer = new Computer();
    public ComputerBuider SetCPU(string cpu)
    {
        _computer.CPU = cpu;
        return this;
    }
    public ComputerBuider SetGPU(string gpu)
    {
        _computer.GPU = gpu;
        return this;
    }
    public ComputerBuider SetRAM(int ram)
    {
        _computer.RAM = ram;
        return this;
    }
    public ComputerBuider SetStorage(int storage)
    {
        _computer.Storage = storage;
        return this;
    }
    public ComputerBuider SetFan(string fan)
    {
        _computer.Fan = fan;
        return this;
    }
    public ComputerBuider SetPowerSupply(string powerSupply)
    {
        _computer.PowerSupply = powerSupply;
        return this;
    }
    public ComputerBuider SetMainboard(string mainboard)
    {
        _computer.Mainboard = mainboard;
        return this;
    }
    public ComputerBuider SetOS(string os)
    {
        _computer.OS = os;
        return this;
    }
    public Computer Build()
    {
        return _computer;
    }

}
class Computer
{
    public string CPU { get; set; }
    public string GPU { get; set; }
    public int RAM { get; set; }
    public int Storage { get; set; }
    public string Fan { get; set; }
    public string PowerSupply { get; set; }
    public string Mainboard { get; set; }
    public string OS { get; set; }
}