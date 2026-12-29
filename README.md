<p><picture><source media="(max-width: 600px)" srcset="assets/v3/intro-phone.svg"><img src="assets/v3/intro.svg" width="100%" align="top" alt="Tyler Buttle, Founder and CEO of Specialty Measures Inc. I lead the team at Specialty Measures Inc. in Kingston, Ontario. We build software that works with instruments, sensors and measurement data, and we take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support."></picture><a href="https://www.specialtymeasures.com/pages/about-us"><picture><source media="(max-width: 600px)" srcset="assets/v3/link-about-phone.svg"><img src="assets/v3/link-about.svg" width="60%" align="top" alt="About Specialty Measures"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v3/link-about-side-phone.svg"><img src="assets/v3/link-about-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v3/skills-phone.svg"><img src="assets/v3/skills.svg" width="100%" align="top" alt="Team skills. Languages: C#, C++, C, Python. Frameworks: .NET, MFC, Visual C++, PySide6. Devices and data: Data acquisition, Instrument control, USB HID, Sensor integration. Applications: Desktop, Web, Cloud, Legacy rewrites."></picture><picture><source media="(max-width: 600px)" srcset="assets/v3/pipeline-phone.svg"><img src="assets/v3/pipeline.svg" width="100%" align="top" alt="From sensor to screen: a sensor signal goes over USB HID to software that acquires, validates and stores it, then to a clear chart."></picture><picture><source media="(max-width: 600px)" srcset="assets/v3/work-phone.svg"><img src="assets/v3/work.svg" width="100%" align="top" alt="What we do. Data acquisition: Software that controls instruments and records their signals. Hardware communication: Host applications that connect to USB devices and sensors. Charting: Displaying measurement data clearly. Testing and assessment: Applications built around standardized procedures. Modernization: Upgrading or rewriting older, unsupported software."></picture><a href="https://www.specialtymeasures.com/pages/custom-software-development"><picture><source media="(max-width: 600px)" srcset="assets/v3/link-software-phone.svg"><img src="assets/v3/link-software.svg" width="60%" align="top" alt="Custom software services"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v3/link-software-side-phone.svg"><img src="assets/v3/link-software-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v3/life-cycle-phone.svg"><img src="assets/v3/life-cycle.svg" width="100%" align="top" alt="Full life cycle: requirements, design, build, validation, deployment, support."></picture><picture><source media="(max-width: 600px)" srcset="assets/activity-phone.svg"><img src="assets/activity.svg" width="100%" align="top" alt="Chart of Tyler Buttle&#x27;s GitHub contributions per week over the last year, updated daily."></picture><picture><source media="(max-width: 600px)" srcset="assets/v3/contact-text-phone.svg"><img src="assets/v3/contact-text.svg" width="100%" align="top" alt="Get in touch. Our repositories are private because most of this is client and product work. If you have a project in mind, my team and I would be happy to talk it through."></picture><a href="https://www.linkedin.com/in/tylerbuttle"><picture><source media="(max-width: 600px)" srcset="assets/v3/link-linkedin-phone.svg"><img src="assets/v3/link-linkedin.svg" width="34%" align="top" alt="Tyler Buttle on LinkedIn"></picture></a><a href="https://www.specialtymeasures.com/pages/contact"><picture><source media="(max-width: 600px)" srcset="assets/v3/link-contact-phone.svg"><img src="assets/v3/link-contact.svg" width="33%" align="top" alt="Contact"></picture></a><a href="https://www.specialtymeasures.com/"><picture><source media="(max-width: 600px)" srcset="assets/v3/link-website-phone.svg"><img src="assets/v3/link-website.svg" width="33%" align="top" alt="Specialty Measures website"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v3/status-phone.svg"><img src="assets/v3/status.svg" width="100%" align="top" alt=""></picture></p>

<details>
<summary><b>Text version: Tyler Buttle, Founder & CEO of Specialty Measures Inc., custom software</b></summary>

## Tyler Buttle

```text
// SOFTWARE ENGINEERING

##### #   # #     ##### ####     ####  #   # ##### ##### #     #####
  #    # #  #     #     #   #    #   # #   #   #     #   #     #
  #     #   #     ####  ####     ####  #   #   #     #   #     ####
  #     #   #     #     #  #     #   # #   #   #     #   #     #
  #     #   ##### ##### #   #    ####   ###    #     #   ##### #####

     /\             /\             /\             /\
    /  \   _       /  \   _       /  \   _       /  \   _
___/    \_/ \_____/    \_/ \_____/    \_/ \_____/    \_/ \__
```

**Founder & CEO, [Specialty Measures Inc.](https://www.specialtymeasures.com/pages/about-us)** · Kingston, Ontario, Canada

I lead the team at Specialty Measures Inc. in Kingston, Ontario. We build software that works with instruments, sensors and measurement data, and we take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support.

### Profile as code

```csharp
namespace SpecialtyMeasures;

public sealed class TylerButtle : IFounder, IChiefExecutive
{
    public string Role     => "Founder & CEO, Specialty Measures Inc.";
    public string Location => "Kingston, Ontario, Canada";
    public string Focus    => "Software for instruments, sensors and measurement data";

    private readonly Team _team = new("Specialty Measures Inc.");

    // What the team works with.
    public string[] Languages    => ["C#", "C++", "C", "Python"];
    public string[] Frameworks   => [".NET", "MFC", "Visual C++", "PySide6"];
    public string[] Devices      => ["Data acquisition", "Instrument control",
                                     "USB HID", "Sensor integration"];
    public string[] Applications => ["Desktop", "Web", "Cloud", "Legacy rewrites"];

    // I set the direction. The team delivers the full life cycle.
    public async Task<Software> LeadAsync(Project project)
    {
        var requirements = await _team.AgreeRequirementsAsync(project);
        var design       = _team.Design(requirements);
        var software     = _team.Build(design);

        _team.Validate(software, requirements);
        await _team.DeployAsync(software);

        return _team.Support(software);
    }
}
```

### Team skills

```text
| Languages         [ C# ] [ C++ ] [ C ] [ Python ]

| Frameworks        [ .NET ] [ MFC ] [ Visual C++ ] [ PySide6 ]

| Devices and data  [ Data acquisition ] [ Instrument control ]
|                   [ USB HID ] [ Sensor integration ]

| Applications      [ Desktop ] [ Web ] [ Cloud ] [ Legacy rewrites ]
```

### From sensor to screen

```text
+------------+      +------------+      +------------+      +------------+
|   SENSOR   |      |  USB HID   |      |  SOFTWARE  |      |   CHART    |
|            |      |            |      |            |      |            |
| .^v^/\v^.^ | o--> |  10110010  | o--> | acquire()  | o--> |    /\      |
| v^.v^.^v.v |      |  11001010  |      | validate() |      | __/  \_/\_ |
|            |      |  00101011  |      | store()    |      |            |
+------------+      +------------+      +------------+      +------------+
  Raw signal         Data packets       Check and store      Clear results
```

### What we do

- **Data acquisition:** software that controls instruments and records their signals
- **Hardware communication:** host applications that connect to USB devices and sensors
- **Charting:** displaying measurement data clearly
- **Testing and assessment:** applications built around standardized procedures
- **Modernization:** upgrading or rewriting older, unsupported software

```diff
@@ Modernization @@
- Older application that nobody supports any more
- Undocumented behaviour
- Hard to change, risky to install
+ Rewritten on a current, supported platform
+ Tested against agreed requirements and documented
+ Maintained, updated and supported
```

<a href="https://www.specialtymeasures.com/pages/custom-software-development"><kbd>Custom software services →</kbd></a>

### Full life cycle

From first requirements to long-term support, one step at a time:

```text
     [1]=>------(2)--------(3)--------(4)--------(5)--------(6)
     [1]========[2]=>------(3)--------(4)--------(5)--------(6)
     [1]========[2]========[3]=>------(4)--------(5)--------(6)
     [1]========[2]========[3]========[4]=>------(5)--------(6)
     [1]========[2]========[3]========[4]========[5]=>------(6)
     [1]========[2]========[3]========[4]========[5]========[6]

Requirements  Design      Build   Validation Deployment   Support

      ^                                                      |
      +-----------------<  then it repeats  <----------------+
```

What our clients can expect at each step:

```text
$ run life-cycle --checklist

  ✓ Requirements   agreed before design starts
  ✓ Design         planned before code is written
  ✓ Build          delivered in stages you can review
  ✓ Validation     tested against the requirements
  ✓ Deployment     installed, configured, team trained
  ✓ Support        maintained as needs change

  6 steps, start to finish
```

### Activity

<!-- activity:start -->

```text
893 contributions in the last year, by week

▁▁▁▁ ▁▁▁▃▂▁  ▁▃▂   ▁▁ ▁▁▂▂ ▇   ▁▁▁▃▁▂▁▁  ▁  ▁▂▅▁▃▅█▂
```

<!-- activity:end -->

### Manual page

```text
TYLER(1)                 Specialty Measures Inc.                TYLER(1)

NAME
       tyler - leads the team building software for instruments and data

SYNOPSIS
       tyler [--language C#|C++|C|Python] [--target desktop|web|cloud]
             [--modernize LEGACY_APP] PROJECT

DESCRIPTION
       Directs the Specialty Measures team, which takes PROJECT from
       first requirements through long-term support. Suited to
       clinical, forensic and research settings.

OPTIONS
       --modernize LEGACY_APP
              Upgrade or rewrite older, unsupported software.

EXAMPLES
       tyler --language C# --target desktop data-acquisition
       tyler --modernize old-lab-software

SEE ALSO
       specialtymeasures.com, linkedin.com/in/tylerbuttle

Kingston, Ontario                                               TYLER(1)
```

### Get in touch

Our repositories are private because most of this is client and product work. If you have a project in mind, my team and I would be happy to talk it through.

<a href="https://www.linkedin.com/in/tylerbuttle"><kbd>Tyler Buttle on LinkedIn →</kbd></a> <a href="https://www.specialtymeasures.com/pages/contact"><kbd>Contact →</kbd></a> <a href="https://www.specialtymeasures.com/"><kbd>Website →</kbd></a>

</details>
