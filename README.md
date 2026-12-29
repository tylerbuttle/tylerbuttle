<p><picture><source media="(max-width: 600px)" srcset="assets/v2/intro-phone.svg"><img src="assets/v2/intro.svg" width="100%" align="top" alt="Tyler Buttle, Founder and CEO of Specialty Measures Inc. I build software that works with instruments, sensors and measurement data. Through Specialty Measures Inc. in Kingston, Ontario, I take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support."></picture><a href="https://www.specialtymeasures.com/pages/about-us"><picture><source media="(max-width: 600px)" srcset="assets/v2/link-about-phone.svg"><img src="assets/v2/link-about.svg" width="60%" align="top" alt="About Specialty Measures"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v2/link-about-side-phone.svg"><img src="assets/v2/link-about-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v2/skills-phone.svg"><img src="assets/v2/skills.svg" width="100%" align="top" alt="Skills. Languages: C#, C++, C, Python. Frameworks: .NET, MFC, Visual C++, PySide6. Devices and data: Data acquisition, Instrument control, USB HID, Sensor integration. Applications: Desktop, Web, Cloud, Legacy rewrites."></picture><picture><source media="(max-width: 600px)" srcset="assets/v2/pipeline-phone.svg"><img src="assets/v2/pipeline.svg" width="100%" align="top" alt="From sensor to screen: a sensor signal goes over USB HID to software that acquires, validates and stores it, then to a clear chart."></picture><picture><source media="(max-width: 600px)" srcset="assets/v2/work-phone.svg"><img src="assets/v2/work.svg" width="100%" align="top" alt="What I work on. Data acquisition: Software that controls instruments and records their signals. Hardware communication: Host applications that connect to USB devices and sensors. Charting: Displaying measurement data clearly. Testing and assessment: Applications built around standardized procedures. Modernization: Upgrading or rewriting older, unsupported software."></picture><a href="https://www.specialtymeasures.com/pages/custom-software-development"><picture><source media="(max-width: 600px)" srcset="assets/v2/link-software-phone.svg"><img src="assets/v2/link-software.svg" width="60%" align="top" alt="Custom software services"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v2/link-software-side-phone.svg"><img src="assets/v2/link-software-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v2/life-cycle-phone.svg"><img src="assets/v2/life-cycle.svg" width="100%" align="top" alt="Full life cycle: requirements, design, build, validation, deployment, support."></picture><picture><source media="(max-width: 600px)" srcset="assets/activity-phone.svg"><img src="assets/activity.svg" width="100%" align="top" alt="Chart of my GitHub contributions per week over the last year, updated daily."></picture><picture><source media="(max-width: 600px)" srcset="assets/v2/contact-text-phone.svg"><img src="assets/v2/contact-text.svg" width="100%" align="top" alt="Get in touch. My repositories are private because most of this is client and product work. If you have a project in mind, I&#x27;m happy to talk it through."></picture><a href="https://www.linkedin.com/in/tylerbuttle"><picture><source media="(max-width: 600px)" srcset="assets/v2/link-linkedin-phone.svg"><img src="assets/v2/link-linkedin.svg" width="34%" align="top" alt="Tyler Buttle on LinkedIn"></picture></a><a href="https://www.specialtymeasures.com/pages/contact"><picture><source media="(max-width: 600px)" srcset="assets/v2/link-contact-phone.svg"><img src="assets/v2/link-contact.svg" width="33%" align="top" alt="Contact"></picture></a><a href="https://www.specialtymeasures.com/"><picture><source media="(max-width: 600px)" srcset="assets/v2/link-website-phone.svg"><img src="assets/v2/link-website.svg" width="33%" align="top" alt="Specialty Measures website"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v2/status-phone.svg"><img src="assets/v2/status.svg" width="100%" align="top" alt=""></picture></p>

<details>
<summary><b>Text version: Tyler Buttle, software engineering and custom software</b></summary>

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

I build software that works with instruments, sensors and measurement data. Through Specialty Measures Inc. in Kingston, Ontario, I take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support.

### Profile as code

```csharp
namespace SpecialtyMeasures;

public sealed class TylerButtle : ISoftwareDeveloper
{
    public string Role     => "Founder & CEO, Specialty Measures Inc.";
    public string Location => "Kingston, Ontario, Canada";
    public string Focus    => "Software for instruments, sensors and measurement data";

    public string[] Languages    => ["C#", "C++", "C", "Python"];
    public string[] Frameworks   => [".NET", "MFC", "Visual C++", "PySide6"];
    public string[] Devices      => ["Data acquisition", "Instrument control",
                                     "USB HID", "Sensor integration"];
    public string[] Applications => ["Desktop", "Web", "Cloud", "Legacy rewrites"];

    // The full life cycle, start to finish.
    public async Task<Software> DeliverAsync(Project project)
    {
        var requirements = await AgreeRequirementsAsync(project);
        var design       = Design(requirements);
        var software     = Build(design);

        Validate(software, requirements);
        await DeployAsync(software);

        return Support(software);
    }
}
```

### Skills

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

### What I work on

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

What each step means for a project:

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
890 contributions in the last year, by week

▁▁▁▁ ▁▁▁▃▂▁  ▁▃▂   ▁▁ ▁▁▂▂ ▇   ▁▁▁▃▁▂▁▁  ▁  ▁▂▅▁▃▅█▂
```

<!-- activity:end -->

### Manual page

```text
TYLER(1)                 Specialty Measures Inc.                TYLER(1)

NAME
       tyler - builds software for instruments, sensors and data

SYNOPSIS
       tyler [--language C#|C++|C|Python] [--target desktop|web|cloud]
             [--modernize LEGACY_APP] PROJECT

DESCRIPTION
       Takes PROJECT from first requirements through long-term support.
       Suited to clinical, forensic and research settings.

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

My repositories are private because most of this is client and product work. If you have a project in mind, I'm happy to talk it through.

<a href="https://www.linkedin.com/in/tylerbuttle"><kbd>Tyler Buttle on LinkedIn →</kbd></a> <a href="https://www.specialtymeasures.com/pages/contact"><kbd>Contact →</kbd></a> <a href="https://www.specialtymeasures.com/"><kbd>Website →</kbd></a>

</details>
