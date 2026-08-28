# TRPatchTools — TalesRunner FileList Maker

<img width="620" height="252" alt="Screenshot 2026-08-29 040213" src="https://github.com/user-attachments/assets/3b2c622f-83f0-4297-9902-b4f1e2d8f46c" />

**TalesRunner FileList Maker** is a patch tool for the Rhaon client (`talesrunner.exe`). It scans your game client folder and writes `filelist.txt` — the manifest the launcher downloads from your web server to see what to patch and how to update client data.

After you publish `filelist.txt`, the patch files, and `patch.xml`, players can start **talesrunner.exe** and enter the game through the Rhaon client as usual.

## What it is for

The official client does not guess which files changed. It asks the patch host for `filelist.txt`, compares it to the files on disk, and downloads anything that is missing or has a different size/MD5.

This program is the maker for that list. You run it on the client you want everyone to match, then put the output on the same web server the launcher already uses (the host/path in `patch.xml`).

## How it works

1. Set **Client Path** to the TalesRunner client folder (or use **Browser**). The default is the folder you launched the program from.
2. Set **Patch Folder Name** (default `filelist_` + today’s date + `_1`, for example `filelist_20260829_1`). That name is written into the header of `filelist.txt` and should match the folder you create on the server.
3. Click **Build**.

The tool only lists:

| On disk | Written in `filelist.txt` |
|---|---|
| `*.pkg` | Package row (`type 0,2`) with size, MD5, pkg checksum, TOC offset/size, TOC MD5 |
| `*.zip` | Each file **inside** the zip (`type 1`) with zip size, uncompressed size, MD5 of the uncompressed file |

Loose dll/png/exe files are not listed. Pack those as **one zip per file** (inner name = the real client file name, e.g. `upfile.st` inside `upfile.st.zip`).

Output is always **`filelist.txt` next to `TRPatchTools.exe`**.

The last line `<end:md5>` is MD5 of the header plus every file line **with no newlines**. The client uses it to check the list was not cut off.

Example:

```
<filelist_20260829_1>
<char1.pkg:116778915,116778915,769824dc...,0,2,1329861984,115159561,1619354,05333e28...>
<upfile.st:641,1120,899d0454...,1,0,0,0,0,>
<end:ce14a39eb5983d1dd1584620859f57ab>
```

## Put the patch on the web server

The Rhaon client reads `patch.xml` to find the patch host. Point that host at your HTTP (or HTTPS) root, then publish three things.

### 1. `filelist.txt`

Copy the generated `filelist.txt` to the patch path on the server, for example:

```text
https://your-patch-host/patch/filelist.txt
```

The first line (`<filelist_20260829_1>` or whatever name you typed) must match the folder in the next step.

### 2. Patch folder (same name as Patch Folder Name)

Create a folder on the server with **the same name** as Patch Folder Name. You can use a short name such as `filelist_2026` if that is what you put in the tool and in the header.

```text
/patch/filelist.txt
/patch/filelist_2026/          ← same name as the header, without < >
    char1.pkg
    char2.pkg
    tr4.pkg
    upfile.st.zip              ← zip whose inner file is upfile.st
    talesrunner.exe.zip
    ...
```

Put every `.pkg` as-is. Put every other client file as a `.zip` in this folder. The launcher downloads from this folder when `filelist.txt` says a file is new or different.

### 3. Update `patch.xml` on the web server (and in the client)

`patch.xml` tells `talesrunner.exe` where the patcher lives. Example:

```xml
<?xml version="1.0" encoding="utf-8"?>
<patcher>
  <zonelist>
    <zone name="TH">
      <host>your-game-login-host</host>
      <patch host="your-patch-host" path="/patch" />
    </zone>
  </zonelist>
  <program defaultparam="TH" />
</patcher>
```

- **`patch host`** — hostname of the web server (no `http://`).
- **`path`** — URL path that contains `filelist.txt` (for example `/patch`).

Upload the updated `patch.xml` to the web server if your setup serves it from there, and keep the client’s `patch.xml` in sync so the Rhaon client uses your host.
