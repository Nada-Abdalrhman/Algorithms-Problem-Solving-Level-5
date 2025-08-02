namespace QueueLine;
using DateTools;
using System.Collections;
using System.Collections.Generic;
public class ClsQueueLine
{
    private short _TotalTickets = 0;
    private short _AverageServeTime = 0;
    private string _Prefix;
    public class ClsTicket
    {
        private short _Number = 0;
        private string _Prefix;
        private string _TicketTime;
        private short _WaitingClients = 0;
        private short _AverageServeTime = 0;
        private short _ExpectedServeTime = 0;
        public ClsTicket(string prefix, short number, short waitingClients, short averageServeTime)
        {
            _Number = number;
            _TicketTime = ClsDate.GetSystemDateTimeString();
            _Prefix = prefix;
            _WaitingClients = waitingClients;
            _AverageServeTime = averageServeTime;
        }
        public string Prefix
        {
            get
            {
                return _Prefix;
            }
        }
        public short Number
        {
            get
            {
                return _Number;
            }
        }
        public string FullNumber()
        {
            return $"{_Prefix}{_Number}";
        }
        public string TicketTime
        {
            get
            {
                return _TicketTime;
            }
        }
        public short WaitingClients
        {
            get
            {
                return _WaitingClients;
            }
        }
        public short ExpectedServeTime
        {
            get
            {
                return (short)(_AverageServeTime * _WaitingClients);
            }
        }
        public void Print()
        {
            Console.WriteLine($"\t\t\t--------------------");
            Console.WriteLine($"\t\t\t\t     {FullNumber()}");
            Console.WriteLine($"\t\t\t\t    {_TicketTime}");
            Console.WriteLine($"\t\t\t    Waiting Clients = {_WaitingClients}");
            Console.WriteLine($"\t\t\t      Serve Time In");
            Console.WriteLine($"\t\t\t        {ExpectedServeTime} Minutes.");
            Console.WriteLine($"\t\t\t--------------------");
        }
    }
    public Queue<ClsTicket> QueueLine = new Queue<ClsTicket>();
    public ClsQueueLine(string prefix, short averageServeTime)
    {
        _Prefix = prefix;
        _TotalTickets = 0;
        _AverageServeTime = averageServeTime;
    }
    public void IssueTicket()
    {
        _TotalTickets++;
        ClsTicket Ticket = new ClsTicket(_Prefix, _TotalTickets, (short)WaitingClients(), _AverageServeTime );
        QueueLine.Enqueue(Ticket);
    }
    public int WaitingClients()
    {
        return QueueLine.Count();
    }
    public string WhoIsNext()
    {
        if (QueueLine.Count == 0)
            return "No Clients Left.";
        else
            return QueueLine.Peek().FullNumber();
    }
    public bool ServeNextClient()
    {
        if (QueueLine.Count == 0)
            return false;
        QueueLine.Dequeue();
        return true;
    }
    public short ServedClients()
    {
        return (short)(_TotalTickets - WaitingClients());
    }
    public void PrintInfo()
    {
        Console.WriteLine($"\t\t\t--------------------");
        Console.WriteLine($"\t\t\t\tQueue Info");
        Console.WriteLine($"\t\t\t--------------------");
        Console.WriteLine($"\t\t\tPrefix          = {_Prefix}");
        Console.WriteLine($"\t\t\tTotal Tickets   = {_TotalTickets}");
        Console.WriteLine($"\t\t\tServed Clients  = {ServedClients()}");
        Console.WriteLine($"\t\t\tWaiting Clients = {ServedClients()}");
    }
    public void PrintTicketsLineRTL()
    {
        if(QueueLine.Count == 0)
            Console.WriteLine($"\t\tTickets: No Tickets.");
        else
            Console.Write($"\n\t\tTickets: ");
        Queue<ClsTicket> TempQueueLine = QueueLine;
        while(!(TempQueueLine.Count() == 0))
        {
            ClsTicket Ticket = TempQueueLine.Peek();
            Console.Write($"{Ticket.FullNumber()} <-- ");
            TempQueueLine.Dequeue();
        }
        Console.Write("\n");
    }
    public void PrintTicketsLineLTR()
    {
        if (QueueLine.Count == 0)
            Console.WriteLine($"\t\tTickets: No Tickets.");
        else
            Console.Write($"\n\t\tTickets: ");
        Queue<ClsTicket> TempQueueLine = QueueLine;
        Stack<ClsTicket> TempStackLine = new Stack<ClsTicket>();
        while (!(TempQueueLine.Count() == 0))
        {
            TempStackLine.Push(TempQueueLine.Peek());
            TempQueueLine.Dequeue();
        }
        while (!(TempStackLine.Count() == 0))
        {
            ClsTicket Ticket = TempStackLine.Peek();
            Console.Write($"{Ticket.FullNumber()} <-- ");
            TempStackLine.Pop();
        }
        Console.Write("\n");
    }
    public void PrintAllTickets()
    {
        Console.WriteLine($"\n\t\t\t     ---Tickets---");
        if(QueueLine.Count == 0)
            Console.WriteLine($"\n\t\t\t  ---No Tickets---");
        Queue<ClsTicket> TempQueueLine = QueueLine;
        while(!(TempQueueLine.Count == 0))
        {
            TempQueueLine.Peek().Print();
            TempQueueLine.Dequeue();
        }
    }
}