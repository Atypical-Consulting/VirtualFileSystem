#### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md 'VirtualFileSystem')
### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md#Atypical.VirtualFileSystem.Core 'Atypical\.VirtualFileSystem\.Core')

## VFSFileCreatedArgs Class

Provides data for the FileCreated event\.

```csharp
public sealed class VFSFileCreatedArgs : Atypical.VirtualFileSystem.Core.VFSEventArgs
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.EventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.eventargs 'System\.EventArgs') → [VFSEventArgs](VFSEventArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSEventArgs') → VFSFileCreatedArgs

| Constructors | |
| :--- | :--- |
| [VFSFileCreatedArgs\(VFSFilePath, string\)](VFSFileCreatedArgs.VFSFileCreatedArgs(VFSFilePath,string).md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.VFSFileCreatedArgs\(Atypical\.VirtualFileSystem\.Core\.VFSFilePath, string\)') | Initializes a new instance of the [VFSFileCreatedArgs](VFSFileCreatedArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs') class\. |

| Properties | |
| :--- | :--- |
| [Content](VFSFileCreatedArgs.Content.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.Content') | Gets the content of the created file\. |
| [Message](VFSFileCreatedArgs.Message.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.Message') | Gets the message\. |
| [MessageTemplate](VFSFileCreatedArgs.MessageTemplate.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.MessageTemplate') | Gets the message template\. |
| [MessageWithMarkup](VFSFileCreatedArgs.MessageWithMarkup.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.MessageWithMarkup') | Gets the message with markup\. |
| [Path](VFSFileCreatedArgs.Path.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.Path') | Gets the path of the created file\. |
| [Timestamp](VFSFileCreatedArgs.Timestamp.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.Timestamp') | Gets the timestamp when the file was created\. |

| Methods | |
| :--- | :--- |
| [ToString\(\)](VFSFileCreatedArgs.ToString().md 'Atypical\.VirtualFileSystem\.Core\.VFSFileCreatedArgs\.ToString\(\)') | Returns a string that represents the current object\. |
