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
