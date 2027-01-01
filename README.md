<p><picture><source media="(max-width: 600px)" srcset="assets/v6/intro-phone.svg"><img src="assets/v6/intro.svg" width="100%" align="top" alt="Tyler Buttle, Founder and CEO of Specialty Measures Inc. We turn a sensor&#x27;s raw signal into a result people can rely on. I lead the team at Specialty Measures Inc. in Kingston, Ontario. We build software that works with instruments, sensors and measurement data, and we take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support."></picture><a href="https://www.specialtymeasures.com/pages/about-us"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-about-phone.svg"><img src="assets/v6/link-about.svg" width="60%" align="top" alt="About Specialty Measures"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v6/link-about-side-phone.svg"><img src="assets/v6/link-about-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/signal-phone.svg"><img src="assets/signal.svg" width="100%" align="top" alt="Live signal test: a simulated noisy sensor signal, the cleaned signal, and six requirements with their measured results. The same results are in the text version below."></picture><a href="https://github.com/tylerbuttle/tylerbuttle/tree/main/signal-demo"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-code-phone.svg"><img src="assets/v6/link-code.svg" width="60%" align="top" alt="Read the source code"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v6/link-code-side-phone.svg"><img src="assets/v6/link-code-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v6/selected-phone.svg"><img src="assets/v6/selected.svg" width="100%" align="top" alt="Selected work"></picture><a href="https://www.specialtymeasures.com/blogs/news/smi-the-royal-phallometric-software-standards"><picture><source media="(max-width: 600px)" srcset="assets/v6/work-royal-phone.svg"><img src="assets/v6/work-royal.svg" width="100%" align="top" alt="The Royal, Ottawa. Since October 2025, in progress. Problem: Testing protocols differ between phallometric labs, so results are harder to compare. Our part: Software that guides each step, so every assessment is run the same way. Outcome: A foundation for consistent, well-documented testing standards."></picture></a><a href="https://www.specialtymeasures.com/blogs/news/specialty-measures-modernizes-camh-kurt-freund-laboratory"><picture><source media="(max-width: 600px)" srcset="assets/v6/work-camh-phone.svg"><img src="assets/v6/work-camh.svg" width="100%" align="top" alt="Kurt Freund Laboratory, CAMH, Toronto. January to November 2026, completed. Problem: A specialist lab that depends on precise instruments needed to be brought up to date. Our part: Led the modernization project from start to finish. Outcome: Completed on time, with the same results as the lab&#x27;s legacy software and hardware."></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v6/work-phone.svg"><img src="assets/v6/work.svg" width="100%" align="top" alt="What we do. Instrument software: Controls devices, records their signals and charts the results. Testing and assessment: Applications built around standardized procedures. Modernization: Upgrading or rewriting older, unsupported software. Tools: C#, C++, C, Python, .NET, MFC, PySide6, USB HID."></picture><a href="https://www.specialtymeasures.com/pages/custom-software-development"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-software-phone.svg"><img src="assets/v6/link-software.svg" width="60%" align="top" alt="Custom software services"></picture></a><picture><source media="(max-width: 600px)" srcset="assets/v6/link-software-side-phone.svg"><img src="assets/v6/link-software-side.svg" width="40%" align="top" alt=""></picture><picture><source media="(max-width: 600px)" srcset="assets/v6/life-cycle-phone.svg"><img src="assets/v6/life-cycle.svg" width="100%" align="top" alt="Full life cycle: requirements, design, build, validation, deployment, support."></picture><picture><source media="(max-width: 600px)" srcset="assets/v6/contact-text-phone.svg"><img src="assets/v6/contact-text.svg" width="100%" align="top" alt="Get in touch. Most of our repositories are private, because they hold client and product work. If you have a project in mind, my team and I would be happy to talk it through."></picture><a href="https://www.linkedin.com/in/tylerbuttle"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-linkedin-phone.svg"><img src="assets/v6/link-linkedin.svg" width="34%" align="top" alt="Tyler Buttle on LinkedIn"></picture></a><a href="https://www.specialtymeasures.com/pages/contact"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-contact-phone.svg"><img src="assets/v6/link-contact.svg" width="33%" align="top" alt="Contact"></picture></a><a href="https://www.specialtymeasures.com/"><picture><source media="(max-width: 600px)" srcset="assets/v6/link-website-phone.svg"><img src="assets/v6/link-website.svg" width="33%" align="top" alt="Specialty Measures website"></picture></a></p>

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

**We turn a sensor's raw signal into a result people can rely on.**

I lead the team at Specialty Measures Inc. in Kingston, Ontario. We build software that works with instruments, sensors and measurement data, and we take on custom projects for clinical, forensic and research settings, from the first requirements through long-term support.

### Live signal test

A small C# program in this repository cleans a simulated sensor signal, then checks itself. It runs every day on new data.

<!-- signal:start -->

Today's example: **20.3 dB** less noise, **12 ms** delay added, **47 of 47** beats found.

| ID | Requirement | Limit | Worst result | Test |
| :-- | :-- | :-- | :-- | :-- |
| R1 | Block 60 Hz mains interference | at least 40 dB | 49 dB | Pass |
| R2 | Improve signal against noise | at least 12 dB | 16.4 dB | Pass |
| R3 | Add little delay | at most 25 ms | 12 ms | Pass |
| R4 | Miss no beats, invent none | 1 error in 1,000 | 0 in 18,851 | Pass |
| R5 | Report every lost sample | 0 hidden | 0 hidden | Pass |
| R6 | Give the same answer every time | 0 changes | 0 changes | Pass |

Worst result across 500 simulated recordings. Last run 2027-01-01.

<!-- signal:end -->

<a href="https://github.com/tylerbuttle/tylerbuttle/tree/main/signal-demo"><kbd>Read the source code →</kbd></a>

### Selected work

**[The Royal, Ottawa](https://www.specialtymeasures.com/blogs/news/smi-the-royal-phallometric-software-standards)** · Since October 2025, in progress

- **Problem:** Testing protocols differ between phallometric labs, so results are harder to compare.
- **Our part:** Software that guides each step, so every assessment is run the same way.
- **Outcome:** A foundation for consistent, well-documented testing standards.

**[Kurt Freund Laboratory, CAMH, Toronto](https://www.specialtymeasures.com/blogs/news/specialty-measures-modernizes-camh-kurt-freund-laboratory)** · January to November 2026, completed

- **Problem:** A specialist lab that depends on precise instruments needed to be brought up to date.
- **Our part:** Led the modernization project from start to finish.
- **Outcome:** Completed on time, with the same results as the lab's legacy software and hardware.

### What we do

- **Instrument software:** controls devices, records their signals and charts the results
- **Testing and assessment:** applications built around standardized procedures
- **Modernization:** upgrading or rewriting older, unsupported software
- **Tools:** C#, C++, C, Python, .NET, MFC, PySide6, USB HID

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

### Get in touch

Most of our repositories are private, because they hold client and product work. If you have a project in mind, my team and I would be happy to talk it through.

<a href="https://www.linkedin.com/in/tylerbuttle"><kbd>Tyler Buttle on LinkedIn →</kbd></a> <a href="https://www.specialtymeasures.com/pages/contact"><kbd>Contact →</kbd></a> <a href="https://www.specialtymeasures.com/"><kbd>Website →</kbd></a>

</details>
