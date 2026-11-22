# BlueGate Labs — Research & Development Register

**Established:** 21 October 2026  
**Scope:** BlueGate Security Monitor and bluegatelabs.au  
**Purpose:** Preserve source reviews, decisions, implementation priorities, dependencies, and publication ideas across future article reviews.

## Operating rules
- Give each article an immutable `ART-###` identifier, recording title, source URL (if supplied), date reviewed, factual confidence, applicability and caveats.
- Record each proposed action with its own task identifier, project, priority, dependency, status and originating article(s).
- Status vocabulary: **Proposed**, **Approved**, **In progress**, **Completed**, **Deferred**. All tasks below are **Proposed**, not user-approved commitments.
- Avoid treating a repository recommendation as permission to copy code, rules or content. Review licensing and validate technical claims before integration or publication.
- Preserve BlueGate's existing `BG-###` numbering: assign actual BG task numbers only after checking the current development journal to prevent collisions.
- On every new article: add its review, merge duplicate ideas into existing tasks, update the ordered schedule, and note changes in a change log.

## Article register

### ART-001 — “10 GitHub repositories every blue teamer should know”
- **Received/reviewed:** 21 October 2026
- **Source:** User-supplied Medium article text (URL and author not supplied)
- **Assessment:** Broadly accurate introductory guide to established security repositories; lacks detailed integration costs, operational tradeoffs, telemetry prerequisites and licence analysis.
- **Highest-value references:** SigmaHQ/Sigma, Red Canary Atomic Red Team, LOLBAS, MITRE ATT&CK STIX.
- **Other references:** Velociraptor, osquery, YARA, GTFOBins, Awesome Incident Response, BlueTeam-Tools.
- **Caveats:** Sigma is a rule format rather than a standalone detection engine; ATT&CK mapping does not prove maliciousness; rules requiring process, registry or file events cannot be implemented using Sysmon Event ID 3 alone; test tools require authorised lab use; check each repository's current licence.
- **Outcome:** Retain as research source. Proposed tasks below; no integrations approved yet.

## Consolidated backlog

| ID | Project | Proposed action | Priority | Depends on | Status | Source |
|---|---|---|---|---|---|---|
| R-BG-001 | BlueGate | Finish process investigation network-event timeline using persisted `BehaviourEvents` | Immediate | Existing BG-062 persistence | Proposed | Existing roadmap |
| R-BG-002 | BlueGate | Add Sysmon Event ID 1 process creation ingestion, including parent/child GUID and command-line handling, with privacy controls | High | Event schema and safe persistence | Proposed | ART-001 |
| R-BG-003 | BlueGate | Study a small Sigma rule subset and implement or translate only rules supported by available telemetry | High | R-BG-002 for process-based rules | Proposed | ART-001 |
| R-BG-004 | BlueGate | Create isolated Atomic Red Team validation workflow; document expected vs observed telemetry and false positives | High | Test lab, baseline detections | Proposed | ART-001 |
| R-BG-005 | BlueGate | Develop evidence-based LOLBAS behavioural detections rather than binary-name-only scoring | High | R-BG-002, R-BG-004 | Proposed | ART-001 |
| R-BG-006 | BlueGate | Add evidence-supported MITRE ATT&CK technique references to rules and investigations | Medium | Detection metadata model | Proposed | ART-001 |
| R-BG-007 | BlueGate | Evaluate osquery and Velociraptor as optional investigation integrations | Later | Agent/server security architecture | Proposed | ART-001 |
| R-BG-008 | BlueGate | Evaluate YARA for file inspection; GTFOBins for a future Linux agent | Later | File telemetry / Linux agent roadmap | Proposed | ART-001 |
| R-WEB-001 | BlueGateLabs.au | Publish original article: building a C# and Sysmon behavioural detection engine | High | Validate current implementation and screenshots | Proposed | ART-001 / BlueGate |
| R-WEB-002 | BlueGateLabs.au | Publish lab: testing BlueGate detections with Atomic Red Team | Medium | R-BG-004 | Proposed | ART-001 |
| R-WEB-003 | BlueGateLabs.au | Publish lab: Windows living-off-the-land detection using LOLBAS | Medium | R-BG-005 | Proposed | ART-001 |
| R-WEB-004 | BlueGateLabs.au | Maintain equal initial prominence for Software Development and Cybersecurity; publish verified progress and demonstrations | Ongoing | Website development | Proposed | Existing website direction |

## Proposed work schedule — sequence, not invented calendar deadlines

### Phase 1 — Resume and consolidate
1. Confirm BlueGate Agent and Server still build and run; verify telemetry and SQLite database.
2. Complete the network-event timeline on the Process Investigation page (R-BG-001).
3. Document and demonstrate the existing architecture for the BlueGateLabs website (R-WEB-001).

### Phase 2 — Better process visibility
4. Design, ingest, and test Sysmon Event ID 1 (R-BG-002).
5. Extend process correlation and evidence display; protect command-line secrets in storage and UI.
6. Map suitable MITRE ATT&CK techniques with evidence and uncertainty (R-BG-006).

### Phase 3 — Detection engineering and validation
7. Select a small, licence-reviewed Sigma rule sample (R-BG-003).
8. Build and document repeatable authorised Atomic Red Team tests (R-BG-004).
9. Implement and tune contextual LOLBAS detection logic (R-BG-005).
10. Publish original lab results (R-WEB-002, R-WEB-003).

### Phase 4 — Optional expansion
11. Assess remote forensic queries using osquery / Velociraptor (R-BG-007).
12. Evaluate YARA and Linux GTFOBins research only when corresponding telemetry/agent features exist (R-BG-008).

## Existing project constraints
- BlueGate uses separate .NET Agent and ASP.NET Server processes, Sysmon Event ID 3, ProcessGuid correlation, SQLite `Behaviour` and `BehaviourEvents` tables, confidence explanations and process investigation pages.
- Engineering workflow: small numbered BG tasks, explicitly identify CURRENT FILE, build/test after each change, and write ADR, journal, timesheet and Git commit documentation.
- BlueGateLabs.au is the shared portal for both cybersecurity and software products, with equal initial prominence. Avoid publishing claims of implemented features until tested.
- Other software priorities, including PantryPal and the proposed NDIS administration application, remain separate from this security-focused register; any schedule changes must respect the user's chosen project priorities.

## Change log
- **2026-10-21:** Register created. Added ART-001, 12 proposed work items and a dependency-based work sequence. No task approvals or deadlines assumed.

---

## Article register — addition

### ART-002 — “Active Directory Penetration Testing Roadmap” (descriptive title)
- **Received/reviewed:** 21 October 2026
- **Source:** User-supplied article text; author, original headline and URL not supplied. The title above describes its contents, rather than claiming an original published title.
- **Scope:** 43 sections on AD discovery, SMB/LDAP/DNS, Kerberos, BloodHound, ACLs, delegation, AD CS, credential exposure, remote administration, lateral movement, logging, remediation and reporting.
- **Assessment:** Useful, largely accurate conceptual checklist and lab roadmap. Not a validated runbook: tool flags and output vary by version, some LDAP examples assume anonymous access, privileges and prerequisites are often omitted, and high-impact credential or authentication tests need explicit scope and safety controls.
- **High-value BlueGate findings:** Windows Security events 4624, 4625, 4768, 4769, 4771 and process creation (4688 or Sysmon ID 1); 4720, 4728 and 4732 for identity/group changes; correlate authentication, process and network events; plan DC and workstation collection separately.
- **Related existing work:** Sysmon Event ID 1 (R-BG-002); MITRE mapping (R-BG-006); repeatable controlled lab validation (R-BG-004). Existing user LLMNR/Responder lab offers an original defensive article opportunity.
- **Caveats:** A Windows workstation's Sysmon ID 3 events alone cannot substantiate most domain authentication or AD CS detections. DC Security log collection, access permissions, auditing, host identity, reliable timestamps and central correlation are prerequisites. A single event ID does not prove an attack. Do not publish or perform unsafe tests on non-authorised systems. Review tool licences and current documentation.
- **Outcome:** Retain and extract scoped engineering and publication proposals below; no implementation approved yet.

## Backlog additions from ART-002

| ID | Project | Proposed action | Priority | Depends on | Status | Source |
|---|---|---|---|---|---|---|
| R-BG-009 | BlueGate | Design multi-source Windows Security event ingestion for authentication (4624, 4625, 4768, 4769, 4771), including DC permissions, audit policy, host identity and checkpointing | High | Reliable Agent collection and data model; multi-host architecture | Proposed | ART-002 |
| R-BG-010 | BlueGate | Correlate authentication, process creation and network telemetry for suspicious remote administration and lateral movement, with false-positive review | Medium | R-BG-002, R-BG-009, time/host correlation | Proposed | ART-002 |
| R-BG-011 | BlueGate | Add identity change events (4720, 4728, 4732) and explainable alert evidence | Medium | R-BG-009, suitable DC audit configuration | Proposed | ART-002 |
| R-BG-012 | BlueGate | Create controlled LLMNR/NBT-NS/Responder defensive detection lab; assess actual available telemetry before claiming detection | High | Isolated AD lab, authorised test plan, logging | Proposed | ART-002 / existing lab |
| R-BG-013 | BlueGate | Evaluate read-only AD/BloodHound-inspired exposure context, delegation and AD CS assessments as a separate optional module | Later | Identity-security scope, permissions and integration design | Proposed | ART-002 |
| R-WEB-005 | BlueGateLabs.au | Publish original LLMNR/NBT-NS poisoning: attacker and defender perspectives, with mitigations and observed lab evidence | High | R-BG-012, documented results and sanitised screenshots | Proposed | ART-002 / existing lab |
| R-WEB-006 | BlueGateLabs.au | Publish an AD authentication detection lab with Windows Security event evidence, detection limitations and remediation | Medium | R-BG-009 and validated lab | Proposed | ART-002 |

## Revised work schedule (after ART-002)

**Phase 1 — Resume existing product work:** Verify Agent/Server/SQLite; complete process network timeline (R-BG-001); prepare an accurate current-state BlueGateLabs article (R-WEB-001). In parallel, outline the previously performed LLMNR lab without implying BlueGate already detects poisoning.

**Phase 2 — Expand process evidence:** Add Sysmon Event ID 1 (R-BG-002), preserve parent-child and command-line evidence safely, map MITRE references (R-BG-006), and define a repeatable isolated validation process (R-BG-004).

**Phase 3 — Publish an early original lab:** Revisit controlled LLMNR/NBT-NS testing (R-BG-012), identify what Windows/Sysmon can and cannot observe, then publish findings (R-WEB-005). This is a relatively independent website deliverable and need not await full AD telemetry support.

**Phase 4 — Build better detections:** Pilot compatible Sigma rules (R-BG-003), develop contextual LOLBAS detections (R-BG-005), and publish validation results (R-WEB-002, R-WEB-003).

**Phase 5 — Domain telemetry:** Design reliable DC Security event ingestion (R-BG-009); add authentication correlation (R-BG-010) and identity-change alerts (R-BG-011); publish an evidence-backed AD detection lab (R-WEB-006). This phase requires deliberate architectural design and should not be folded casually into Event ID 3 processing.

**Phase 6 — Optional future capabilities:** Explore BloodHound-inspired exposure context and AD CS (R-BG-013), osquery/Velociraptor (R-BG-007), YARA/Linux (R-BG-008). Preserve the user's other product priorities.

## Additional decisions and caveats
- ART-002 expands the backlog but does not override previously agreed priorities or constitute approval to implement.
- Distinguish *endpoint telemetry* from *domain-controller authentication telemetry*. Host identity, privileges, timestamp normalization, event source and audit-policy dependencies must be explicit.
- Publication material must be original and evidence-based, not copied from Medium articles. The LLMNR article should incorporate results from the user's own lab.

## Change log — continued
- **2026-10-21 (v1.1):** Reviewed ART-002, added seven proposals (R-BG-009 through R-BG-013, R-WEB-005 through R-WEB-006), and revised the dependency-based schedule to include LLMNR and AD telemetry work. Total tracked proposals: 19. All additions remain Proposed.
