# Security policy

This policy explains how to report security vulnerabilities in StockSentinel and how dependency audit findings are handled.

## Reporting a vulnerability

Please report suspected vulnerabilities privately through GitHub's **Report a vulnerability** option in the repository's Security tab when private vulnerability reporting is available. If that option is unavailable, contact the repository owner privately through GitHub before disclosing details publicly. Do not file a public issue containing exploit details or sensitive information.

Include the affected component and version, impact, reproduction conditions, and any suggested mitigation. Allow maintainers reasonable time to investigate and coordinate a fix before public disclosure.

## Dependency audits

NuGet audit warnings are never suppressed. Review vulnerable direct and transitive dependencies, identify the dependency path, and update to a patched compatible version. Do not silence advisories through warning configuration or ignore lists.

## Supported versions

This project is in early development. No released versions or support window have been established yet.
