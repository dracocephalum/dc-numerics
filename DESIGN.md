# Design

Why the repository is shaped as it is, where a reader could not tell from
the code. What a type does is in its own comment, and how a component is
run in its `README.md`.

## The repository is versioned as one, and a build says what kind it is

[`Version.props`](Version.props) holds one number, and every package built
beneath it takes that number: major for a change that breaks a caller,
minor for one that does not, patch for a fix, and below 1.0.0 a break
raises the minor. It is always the next release's number, and raising it
is an ordinary change.

What follows the number is written nowhere.
[`Packaging.props`](Packaging.props) derives it from the kind of build:
`0.1.0-dev` on a developer's machine and for a pull request, which goes
nowhere; `0.1.0-ci.42` from the default branch, which goes to the host's
registry beside the repository; and the number alone, or with the label
`Version.props` names, for a release, which goes to nuget.org and is the
only thing that does. The rule is
[`agentics/rules/delivery/delivery.md`](agentics/rules/delivery/delivery.md).

There is no baseline yet: nothing has been released, so nothing is
compared when a package is packed.
