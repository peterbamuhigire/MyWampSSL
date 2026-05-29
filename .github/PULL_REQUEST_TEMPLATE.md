## Summary

What does this PR change and why?

Fixes # (issue)

## Type of change

- [ ] Bug fix
- [ ] New feature
- [ ] Refactor / cleanup
- [ ] Documentation
- [ ] Build / CI / packaging

## Testing

- [ ] `dotnet build -c Release` succeeds
- [ ] Tested against a real WampServer install (required if this touches the
      cert, vhosts, hosts, or service code paths)

Describe what you tested:

```
<steps / results>
```

## Checklist

- [ ] My change preserves the **merge, not replace** behavior for vhosts/hosts
- [ ] Backup + rollback still work for any path I modified
- [ ] I updated the README / docs if behavior changed
- [ ] No secrets, machine-specific paths, or generated certs are committed
