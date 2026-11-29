
using ConsoleApp6;
using System.Globalization;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Services;

namespace UniversityEventsConsole
{
    internal class Program
    {
        static List<Event> events = new List<Event>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== UNIVERSITY EVENTS =====");
                Console.WriteLine("1. Add New Event");
                Console.WriteLine("2. Show All Events");
                Console.WriteLine("3. Find Event By ID");
                Console.WriteLine("4. Exit");

                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddEvent();
                            break;

                        case "2":
                            ShowAllEvents();
                            break;

                        case "3":
                            FindEventById();
                            break;

                        case "4":
                            running = false;
                            EventLogger.Log("Exit", "Success");
                            Console.WriteLine("Program finished!");
                            break;

                        default:
                            throw new ArgumentException("Wrong menu choice!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    EventLogger.Log("Menu Operation", "Error: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine("Operation completed.");
                }
            }
        }

    
        static void AddEvent()
        {
            string result = "Success";

            try
            {
                Console.Write("Enter event name: ");
                string name = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new InvalidEventException(
                        "Event name cannot be empty!"
                    );
                }

                Console.Write("Enter event date (yyyy-MM-dd): ");
                string dateInput = Console.ReadLine() ?? "";

                if (!DateTime.TryParseExact(
                    dateInput,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime eventDate))
                {
                    throw new InvalidEventException(
                        "Invalid event date!"
                    );
                }

                if (eventDate.Date < DateTime.Today)
                {
                    throw new InvalidEventException(
                        "Event date cannot be in the past!"
                    );
                }

                Console.Write("Enter maximum participants: ");
                string participantInput = Console.ReadLine() ?? "";

                if (!int.TryParse(participantInput, out int maxParticipants))
                {
                    throw new InvalidEventException(
                        "Participant count must be a number!"
                    );
                }

                if (maxParticipants <= 0)
                {
                    throw new InvalidEventException(
                        "Maximum participants must be greater than zero!"
                    );
                }

                Event newEvent = new Event
                {
                    Id = nextId++,
                    Name = name.Trim(),
                    EventDate = eventDate,
                    MaxParticipants = maxParticipants
                };

                events.Add(newEvent);

                Console.WriteLine("Event added successfully!");
                Console.WriteLine($"Event ID: {newEvent.Id}");
            }
            catch (InvalidEventException ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine("Validation Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                EventLogger.Log("Add Event", result);
                Console.WriteLine("Add Event operation completed.");
            }
        }

        static void ShowAllEvents()
        {
            string result = "Success";

            try
            {
                if (events.Count == 0)
                {
                    Console.WriteLine("No events available!");
                    return;
                }

                foreach (Event item in events)
                {
                    Console.WriteLine("\n--------------------");
                    Console.WriteLine($"ID: {item.Id}");
                    Console.WriteLine($"Name: {item.Name}");
                    Console.WriteLine($"Date: {item.EventDate:yyyy-MM-dd}");
                    Console.WriteLine($"Maximum Participants: {item.MaxParticipants}");
                }
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine(ex.Message);
            }
            finally
            {
                EventLogger.Log("Show Events", result);
                Console.WriteLine("Show Events operation completed.");
            }
        }

   
        static void FindEventById()
        {
            string result = "Success";

            try
            {
                Console.Write("Enter event ID: ");
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int id))
                {
                    throw new FormatException(
                        "ID must contain numbers only!"
                    );
                }

                Event? foundEvent = events.FirstOrDefault(
                    x => x.Id == id
                );

                if (foundEvent == null)
                {
                    throw new KeyNotFoundException(
                        "Event not found!"
                    );
                }

                Console.WriteLine("\nEvent found!");
                Console.WriteLine($"ID: {foundEvent.Id}");
                Console.WriteLine($"Name: {foundEvent.Name}");
                Console.WriteLine($"Date: {foundEvent.EventDate:yyyy-MM-dd}");
                Console.WriteLine($"Maximum Participants: {foundEvent.MaxParticipants}");
            }
            catch (FormatException ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message;
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                EventLogger.Log("Find Event", result);
                Console.WriteLine("Find Event operation completed.");
            }
        }
    }
}
