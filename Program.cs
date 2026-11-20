using System.Collections;
using oisp_console.Models;
using oisp_console.Repositories;
using oisp_console.Tools;


Adresa a = new("janka", "15", "novi sad", "srb");

Posetilac p = new("123", "ugi", "star", DateTime.Now, a, "2130890", "ugi@gmail", 3, StatusPosetioca.P, 8.3, [], []);

Knjiga k = new("234", "naziv", "triler", DateTime.Now, 999f, 67, [], null, [p], [p]);

Kupovina ku = new(p, k, DateTime.Now, 4, "iujsdhfgiuagf");
