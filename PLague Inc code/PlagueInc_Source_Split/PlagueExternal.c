typedef unsigned char   undefined;

typedef unsigned char    bool;
typedef unsigned char    byte;
typedef unsigned int    dword;
float10
typedef unsigned long long    GUID;
typedef pointer32 ImageBaseOffset32;

typedef long long    longlong;
typedef unsigned int    uint;
typedef unsigned long long    ulonglong;
typedef unsigned char    undefined1;
typedef unsigned short    undefined2;
typedef unsigned int    undefined4;
typedef unsigned long long    undefined8;
typedef unsigned short    ushort;
typedef short    wchar_t;
typedef unsigned short    word;
typedef union IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryUnion IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryUnion, *PIMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryUnion;

typedef struct IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct, *PIMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct;

struct IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct {
    dword OffsetToDirectory:31;
    dword DataIsDirectory:1;
};

union IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryUnion {
    dword OffsetToData;
    struct IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryStruct;
};

typedef unsigned short    wchar16;
typedef struct IMAGE_OPTIONAL_HEADER32 IMAGE_OPTIONAL_HEADER32, *PIMAGE_OPTIONAL_HEADER32;

typedef struct IMAGE_DATA_DIRECTORY IMAGE_DATA_DIRECTORY, *PIMAGE_DATA_DIRECTORY;

struct IMAGE_DATA_DIRECTORY {
    ImageBaseOffset32 VirtualAddress;
    dword Size;
};

struct IMAGE_OPTIONAL_HEADER32 {
    word Magic;
    byte MajorLinkerVersion;
    byte MinorLinkerVersion;
    dword SizeOfCode;
    dword SizeOfInitializedData;
    dword SizeOfUninitializedData;
    ImageBaseOffset32 AddressOfEntryPoint;
    ImageBaseOffset32 BaseOfCode;
    ImageBaseOffset32 BaseOfData;
    pointer32 ImageBase;
    dword SectionAlignment;
    dword FileAlignment;
    word MajorOperatingSystemVersion;
    word MinorOperatingSystemVersion;
    word MajorImageVersion;
    word MinorImageVersion;
    word MajorSubsystemVersion;
    word MinorSubsystemVersion;
    dword Win32VersionValue;
    dword SizeOfImage;
    dword SizeOfHeaders;
    dword CheckSum;
    word Subsystem;
    word DllCharacteristics;
    dword SizeOfStackReserve;
    dword SizeOfStackCommit;
    dword SizeOfHeapReserve;
    dword SizeOfHeapCommit;
    dword LoaderFlags;
    dword NumberOfRvaAndSizes;
    struct IMAGE_DATA_DIRECTORY DataDirectory[16];
};

typedef struct IMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct IMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct, *PIMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct;

struct IMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct {
    dword NameOffset:31;
    dword NameIsString:1;
};

typedef struct IMAGE_DEBUG_DIRECTORY IMAGE_DEBUG_DIRECTORY, *PIMAGE_DEBUG_DIRECTORY;

struct IMAGE_DEBUG_DIRECTORY {
    dword Characteristics;
    dword TimeDateStamp;
    word MajorVersion;
    word MinorVersion;
    dword Type;
    dword SizeOfData;
    dword AddressOfRawData;
    dword PointerToRawData;
};

typedef struct IMAGE_FILE_HEADER IMAGE_FILE_HEADER, *PIMAGE_FILE_HEADER;

struct IMAGE_FILE_HEADER {
    word Machine; // 332
    word NumberOfSections;
    dword TimeDateStamp;
    dword PointerToSymbolTable;
    dword NumberOfSymbols;
    word SizeOfOptionalHeader;
    word Characteristics;
};

typedef struct IMAGE_NT_HEADERS32 IMAGE_NT_HEADERS32, *PIMAGE_NT_HEADERS32;

struct IMAGE_NT_HEADERS32 {
    char Signature[4];
    struct IMAGE_FILE_HEADER FileHeader;
    struct IMAGE_OPTIONAL_HEADER32 OptionalHeader;
};

typedef struct IMAGE_RESOURCE_DIRECTORY_ENTRY IMAGE_RESOURCE_DIRECTORY_ENTRY, *PIMAGE_RESOURCE_DIRECTORY_ENTRY;

typedef union IMAGE_RESOURCE_DIRECTORY_ENTRY_NameUnion IMAGE_RESOURCE_DIRECTORY_ENTRY_NameUnion, *PIMAGE_RESOURCE_DIRECTORY_ENTRY_NameUnion;

union IMAGE_RESOURCE_DIRECTORY_ENTRY_NameUnion {
    struct IMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct IMAGE_RESOURCE_DIRECTORY_ENTRY_NameStruct;
    dword Name;
    word Id;
};

struct IMAGE_RESOURCE_DIRECTORY_ENTRY {
    union IMAGE_RESOURCE_DIRECTORY_ENTRY_NameUnion NameUnion;
    union IMAGE_RESOURCE_DIRECTORY_ENTRY_DirectoryUnion DirectoryUnion;
};

typedef struct IMAGE_SECTION_HEADER IMAGE_SECTION_HEADER, *PIMAGE_SECTION_HEADER;

typedef union Misc Misc, *PMisc;

typedef enum SectionFlags {
    IMAGE_SCN_TYPE_NO_PAD=8,
    IMAGE_SCN_RESERVED_0001=16,
    IMAGE_SCN_CNT_CODE=32,
    IMAGE_SCN_CNT_INITIALIZED_DATA=64,
    IMAGE_SCN_CNT_UNINITIALIZED_DATA=128,
    IMAGE_SCN_LNK_OTHER=256,
    IMAGE_SCN_LNK_INFO=512,
    IMAGE_SCN_RESERVED_0040=1024,
    IMAGE_SCN_LNK_REMOVE=2048,
    IMAGE_SCN_LNK_COMDAT=4096,
    IMAGE_SCN_GPREL=32768,
    IMAGE_SCN_MEM_16BIT=131072,
    IMAGE_SCN_MEM_PURGEABLE=131072,
    IMAGE_SCN_MEM_LOCKED=262144,
    IMAGE_SCN_MEM_PRELOAD=524288,
    IMAGE_SCN_ALIGN_1BYTES=1048576,
    IMAGE_SCN_ALIGN_2BYTES=2097152,
    IMAGE_SCN_ALIGN_4BYTES=3145728,
    IMAGE_SCN_ALIGN_8BYTES=4194304,
    IMAGE_SCN_ALIGN_16BYTES=5242880,
    IMAGE_SCN_ALIGN_32BYTES=6291456,
    IMAGE_SCN_ALIGN_64BYTES=7340032,
    IMAGE_SCN_ALIGN_128BYTES=8388608,
    IMAGE_SCN_ALIGN_256BYTES=9437184,
    IMAGE_SCN_ALIGN_512BYTES=10485760,
    IMAGE_SCN_ALIGN_1024BYTES=11534336,
    IMAGE_SCN_ALIGN_2048BYTES=12582912,
    IMAGE_SCN_ALIGN_4096BYTES=13631488,
    IMAGE_SCN_ALIGN_8192BYTES=14680064,
    IMAGE_SCN_LNK_NRELOC_OVFL=16777216,
    IMAGE_SCN_MEM_DISCARDABLE=33554432,
    IMAGE_SCN_MEM_NOT_CACHED=67108864,
    IMAGE_SCN_MEM_NOT_PAGED=134217728,
    IMAGE_SCN_MEM_SHARED=268435456,
    IMAGE_SCN_MEM_EXECUTE=536870912,
    IMAGE_SCN_MEM_READ=1073741824,
    IMAGE_SCN_MEM_WRITE=2147483648
} SectionFlags;

union Misc {
    dword PhysicalAddress;
    dword VirtualSize;
};

struct IMAGE_SECTION_HEADER {
    char Name[8];
    union Misc Misc;
    ImageBaseOffset32 VirtualAddress;
    dword SizeOfRawData;
    dword PointerToRawData;
    dword PointerToRelocations;
    dword PointerToLinenumbers;
    word NumberOfRelocations;
    word NumberOfLinenumbers;
    enum SectionFlags Characteristics;
};

typedef struct IMAGE_RESOURCE_DATA_ENTRY IMAGE_RESOURCE_DATA_ENTRY, *PIMAGE_RESOURCE_DATA_ENTRY;

struct IMAGE_RESOURCE_DATA_ENTRY {
    dword OffsetToData;
    dword Size;
    dword CodePage;
    dword Reserved;
};

typedef enum IMAGE_GUARD_FLAGS {
    IMAGE_GUARD_CF_INSTRUMENTED=256,
    IMAGE_GUARD_CFW_INSTRUMENTED=512,
    IMAGE_GUARD_CF_FUNCTION_TABLE_PRESENT=1024,
    IMAGE_GUARD_SECURITY_COOKIE_UNUSED=2048,
    IMAGE_GUARD_PROTECT_DELAYLOAD_IAT=4096,
    IMAGE_GUARD_DELAYLOAD_IAT_IN_ITS_OWN_SECTION=8192,
    IMAGE_GUARD_CF_EXPORT_SUPPRESSION_INFO_PRESENT=16384,
    IMAGE_GUARD_CF_ENABLE_EXPORT_SUPPRESSION=32768,
    IMAGE_GUARD_CF_LONGJUMP_TABLE_PRESENT=65536,
    IMAGE_GUARD_RF_INSTRUMENTED=131072,
    IMAGE_GUARD_RF_ENABLE=262144,
    IMAGE_GUARD_RF_STRICT=524288,
    IMAGE_GUARD_CF_FUNCTION_TABLE_SIZE_MASK_1=268435456,
    IMAGE_GUARD_CF_FUNCTION_TABLE_SIZE_MASK_2=536870912,
    IMAGE_GUARD_CF_FUNCTION_TABLE_SIZE_MASK_4=1073741824,
    IMAGE_GUARD_CF_FUNCTION_TABLE_SIZE_MASK_8=2147483648
} IMAGE_GUARD_FLAGS;

typedef struct IMAGE_RESOURCE_DIRECTORY IMAGE_RESOURCE_DIRECTORY, *PIMAGE_RESOURCE_DIRECTORY;

struct IMAGE_RESOURCE_DIRECTORY {
    dword Characteristics;
    dword TimeDateStamp;
    word MajorVersion;
    word MinorVersion;
    word NumberOfNamedEntries;
    word NumberOfIdEntries;
};

typedef struct IMAGE_DIRECTORY_ENTRY_EXPORT IMAGE_DIRECTORY_ENTRY_EXPORT, *PIMAGE_DIRECTORY_ENTRY_EXPORT;

struct IMAGE_DIRECTORY_ENTRY_EXPORT {
    dword Characteristics;
    dword TimeDateStamp;
    word MajorVersion;
    word MinorVersion;
    ImageBaseOffset32 Name;
    dword Base;
    dword NumberOfFunctions;
    dword NumberOfNames;
    ImageBaseOffset32 AddressOfFunctions;
    ImageBaseOffset32 AddressOfNames;
    ImageBaseOffset32 AddressOfNameOrdinals;
};

typedef struct IMAGE_LOAD_CONFIG_DIRECTORY32 IMAGE_LOAD_CONFIG_DIRECTORY32, *PIMAGE_LOAD_CONFIG_DIRECTORY32;

struct IMAGE_LOAD_CONFIG_DIRECTORY32 {
    dword Size;
    dword TimeDateStamp;
    word MajorVersion;
    word MinorVersion;
    dword GlobalFlagsClear;
    dword GlobalFlagsSet;
    dword CriticalSectionDefaultTimeout;
    dword DeCommitFreeBlockThreshold;
    dword DeCommitTotalFreeThreshold;
    pointer32 LockPrefixTable;
    dword MaximumAllocationSize;
    dword VirtualMemoryThreshold;
    dword ProcessHeapFlags;
    dword ProcessAffinityMask;
    word CsdVersion;
    word DependentLoadFlags;
    pointer32 EditList;
    pointer32 SecurityCookie;
    pointer32 SEHandlerTable;
    dword SEHandlerCount;
    pointer32 GuardCFCCheckFunctionPointer;
    pointer32 GuardCFDispatchFunctionPointer;
    pointer32 GuardCFFunctionTable;
    dword GuardCFFunctionCount;
    enum IMAGE_GUARD_FLAGS GuardFlags;
};

typedef struct IMAGE_DOS_HEADER IMAGE_DOS_HEADER, *PIMAGE_DOS_HEADER;

struct IMAGE_DOS_HEADER {
    char e_magic[2]; // Magic number
    word e_cblp; // Bytes of last page
    word e_cp; // Pages in file
    word e_crlc; // Relocations
    word e_cparhdr; // Size of header in paragraphs
    word e_minalloc; // Minimum extra paragraphs needed
    word e_maxalloc; // Maximum extra paragraphs needed
    word e_ss; // Initial (relative) SS value
    word e_sp; // Initial SP value
    word e_csum; // Checksum
    word e_ip; // Initial IP value
    word e_cs; // Initial (relative) CS value
    word e_lfarlc; // File address of relocation table
    word e_ovno; // Overlay number
    word e_res[4][4]; // Reserved words
    word e_oemid; // OEM identifier (for e_oeminfo)
    word e_oeminfo; // OEM information; e_oemid specific
    word e_res2[10][10]; // Reserved words
    dword e_lfanew; // File address of new exe header
    byte e_program[64]; // Actual DOS program
};

typedef struct DotNetPdbInfo DotNetPdbInfo, *PDotNetPdbInfo;

struct DotNetPdbInfo {
    char signature[4];
    GUID guid;
    dword age;
    char pdbpath[108];
};



undefined FUN_10001123;
undefined DAT_1001b1cc;
undefined4 DAT_10024230;
undefined4 DAT_1002422c;
undefined4 DAT_10024228;
undefined *DAT_10024230;
undefined *DAT_10024228;
undefined *DAT_1002422c;
undefined DAT_10024220;
int DAT_10023004;
int DAT_10023b3c;
int DAT_10023818;
undefined DAT_1001b114;
undefined DAT_1001b118;
undefined DAT_1001b11c;
undefined DAT_1001b12c;
undefined4 DAT_10021c90;
undefined DAT_10021cb0;
undefined DAT_10023920;
undefined DAT_1002391c;
undefined DAT_10023918;
undefined DAT_10023914;
undefined DAT_10023910;
undefined DAT_1002390c;
undefined DAT_10023938;
undefined DAT_1002392c;
undefined DAT_10023908;
undefined DAT_10023904;
undefined DAT_10023900;
undefined DAT_100238fc;
undefined DAT_10023930;
undefined DAT_10023924;
undefined4 DAT_10023928;
undefined DAT_10023934;
undefined DAT_10023870;
undefined DAT_1002382c;
undefined DAT_10023820;
undefined DAT_10023824;
undefined DAT_10023830;
undefined4 DAT_10023004;
undefined4 DAT_10023000;
undefined4 DAT_10023834;
undefined *PTR_DAT_1001b154;
uint DAT_10023004;
int DAT_10023b40;
undefined1 DAT_10023b5c;
undefined4 DAT_10023b44;
uint DAT_10023b48;
uint DAT_10023b4c;
undefined4 DAT_10023b50;
uint DAT_10023b54;
uint DAT_10023b58;
undefined DAT_10021cf0;
char DAT_10023b5c;
uint DAT_10023b44;
uint DAT_10023000;
undefined DAT_10023b60;
undefined DAT_10023b68;
undefined DAT_1002423c;
undefined DAT_10023b70;
pointer PTR_FUN_1001b180;
pointer PTR_FUN_1001b19c;
undefined *PTR_FUN_1001b160;
undefined DAT_10021d0c;
undefined DAT_10021d60;
undefined4 DAT_10023b74;
uint DAT_10023010;
uint DAT_10023b78;
int DAT_10024238;
pointer PTR_FUN_1001b1c0;
undefined4 DAT_100241ec;
uint DAT_10023018;
undefined DAT_10021821;
undefined DAT_1002185d;
undefined *DAT_10024240;
undefined4 DAT_1001b1f0;
undefined4 DAT_10023b8c;
undefined *PTR_u_advapi32_1001b210;
undefined4 DAT_10023b7c;
undefined DAT_1001b2c0;
undefined DAT_1001b2d4;
undefined DAT_1001b2ec;
undefined DAT_1001b300;
undefined DAT_1001b318;
undefined DAT_1001b32c;
undefined DAT_1001b33c;
undefined DAT_1001b350;
undefined DAT_1001b364;
undefined LAB_1000c690;
undefined DAT_10023bb0;
int DAT_10023060;
uint DAT_10023060;
undefined FUN_1000c75e;
int DAT_10023bf0;
undefined DAT_10023bd8;
undefined DAT_10023bc0;
undefined DAT_10023bf4;
undefined4 DAT_10023078;
undefined4 DAT_10023074;
undefined4 DAT_1002307c;
int DAT_10023d90;
undefined *PTR_PTR_100231f0;
undefined *PTR_DAT_100231f4;
undefined DAT_1001bac8;
undefined DAT_1001bae8;
undefined DAT_10023c34;
undefined DAT_10021da0;
char DAT_10023c40;
uint DAT_10023c3c;
undefined4 DAT_10023c38;
undefined DAT_1001b130;
undefined DAT_1001b140;
undefined DAT_1001b144;
undefined DAT_1001b148;
undefined DAT_10021dc0;
undefined4 DAT_10023c3c;
byte *DAT_100241e0;
undefined DAT_100241e8;
undefined DAT_100241d4;
undefined DAT_100241d8;
undefined DAT_10023c48;
undefined4 DAT_10023d50;
int *DAT_10023d5c;
int *DAT_10023d58;
undefined DAT_10021de8;
undefined DAT_10021e08;
pointer PTR_LAB_1001bc28;
undefined4 DAT_1001bca0;
byte DAT_10023080;
undefined DAT_10023d78;
undefined *PTR_DAT_10023138;
undefined UNK_1001bca4;
undefined DAT_10023088;
undefined DAT_10023084;
int DAT_10023b74;
undefined DAT_10021e68;
undefined DAT_10021e88;
undefined4 DAT_100234f8;
undefined DAT_10021ea8;
undefined DAT_10021e48;
undefined DAT_1001bb60;
undefined * *DAT_10023d94;
pointer PTR_DAT_10023138;
int DAT_1002308c;
int DAT_10023d94;
uint DAT_1002371c;
undefined *PTR_DAT_10023718;
undefined DAT_1001be08;
undefined DAT_1001be0c;
undefined DAT_1001be10;
undefined DAT_1001be14;
uint DAT_10023d84;
undefined4 DAT_10023d90;
undefined DAT_10023fa0;
undefined DAT_10024130;
undefined *PTR_u_api-ms-win-appmodel-runtime-l1-1_1001c318;
undefined4 DAT_100240e0;
undefined DAT_1001c7b8;
undefined DAT_1001c7c0;
undefined DAT_1001c7c8;
undefined DAT_1001c7d0;
undefined DAT_1001c7d8;
undefined DAT_1001c7f4;
undefined DAT_1001c7fc;
undefined DAT_1001c814;
int DAT_100241b0;
undefined FUN_10011444;
undefined DAT_10021f28;
undefined DAT_100241b8;
undefined DAT_100241bc;
undefined DAT_100241b4;
undefined DAT_100232f0;
undefined DAT_100233f8;
undefined DAT_100241c0;
undefined4 DAT_100241cc;
undefined DAT_1002371c;
char DAT_100241d0;
undefined DAT_10021f08;
int DAT_100241cc;
undefined1 DAT_100231fc;
undefined4 DAT_10023200;
undefined DAT_100241f8;
undefined DAT_10021f68;
undefined DAT_100241f0;
undefined DAT_100241f4;
undefined DAT_100241fc;
undefined DAT_10021f48;
undefined DAT_10024200;
undefined4 DAT_10024204;
undefined DAT_100231f8;
pointer PTR_DAT_10023728;
undefined *PTR_DAT_1001c1b0;
undefined DAT_10021f88;
undefined UNK_1001ce70;
undefined UNK_1001d774;
undefined DAT_1001d776;
undefined DAT_1001d777;
undefined2 DAT_1001d80c;
uint DAT_10023f98;
undefined DAT_10023d98;
undefined *PTR_DAT_10023734;
undefined *PTR_DAT_10023738;
undefined *PTR_DAT_1002373c;
undefined *PTR_DAT_10023740;
undefined *PTR_DAT_10023744;
undefined *PTR_DAT_10023748;
undefined *PTR_DAT_1002374c;
undefined *PTR_DAT_10023760;
undefined *PTR_DAT_10023764;
undefined *PTR_DAT_10023768;
undefined *PTR_DAT_1002376c;
undefined *PTR_DAT_10023770;
undefined *PTR_DAT_10023774;
undefined *PTR_DAT_10023728;
undefined *PTR_DAT_1002372c;
undefined *PTR_DAT_10023730;
undefined *PTR_DAT_10023758;
undefined *PTR_DAT_1002375c;
pointer PTR_DAT_1001e980;
undefined DAT_1001e984;
undefined DAT_1001d860;
int DAT_10024248;
uint null;
int DAT_10024214;
undefined DAT_1001f980;
undefined UNK_1001f988;
undefined DAT_1001fb60;
undefined UNK_1001fb68;
undefined DAT_1001ff70;
undefined UNK_1001ff78;
int DAT_10024218;
undefined4 DAT_10024244;
undefined FUN_100126a0;
int DAT_10023780;
undefined DAT_1001fb40;
undefined DAT_1001fb4c;
undefined4 DAT_10020410;
undefined UNK_10020414;
undefined4 DAT_10023780;
IMAGE_DOS_HEADER IMAGE_DOS_HEADER_10000000;
undefined FUN_1000be10;
pointer switchdataD_10018e54;
pointer switchdataD_100193d4;
uint DAT_10023b74;
undefined8 DAT_10020a88;
undefined UNK_10020d08;
undefined DAT_10020cd0;
undefined DAT_10020cf0;
undefined DAT_10020d00;
undefined DAT_10021110;
undefined UNK_10021118;
undefined DAT_10021560;
undefined UNK_10021568;

uint __cdecl FUN_10001000(int param_1,int param_2,undefined4 param_3,undefined4 param_4)

{
  uint uVar1;
  
  if (param_2 == 0) {
    param_2 = param_1 + 0x20;
  }
  *(undefined4 *)(param_1 + 0x30) = param_3;
  *(undefined4 *)(param_1 + 0x34) = param_4;
  uVar1 = FUN_1000c36b(param_2,FUN_10001123,param_1,param_1 + 0x18);
  if (uVar1 == 0) {
    FUN_1000105d(param_1,2,*(ushort **)(param_1 + 4),(uint)**(ushort **)(param_1 + 4));
  }
  else if (0 < (int)uVar1) {
    uVar1 = uVar1 & 0xffff | 0x80070000;
  }
  return uVar1;
}



uint __cdecl FUN_1000105d(int param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  uint uVar1;
  
  uVar1 = FUN_1000c3ab(*(undefined4 *)(param_1 + 0x18),*(undefined4 *)(param_1 + 0x1c),param_2,
                       param_3,param_4);
  if (0 < (int)uVar1) {
    uVar1 = uVar1 & 0xffff | 0x80070000;
  }
  return uVar1;
}



void __cdecl FUN_10001088(int param_1)

{
  FUN_1000c3ee(*(undefined4 *)(param_1 + 0x18),*(undefined4 *)(param_1 + 0x1c));
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined4 *)(param_1 + 0x1c) = 0;
  return;
}



void __cdecl FUN_100010a7(undefined4 *param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  
  iVar2 = 0;
  pcVar3 = "";
  if (param_2 != (char *)0x0) {
    pcVar3 = param_2;
    do {
      cVar1 = *pcVar3;
      pcVar3 = pcVar3 + 1;
    } while (cVar1 != '\0');
    iVar2 = (int)pcVar3 - (int)(param_2 + 1);
    pcVar3 = param_2;
  }
  param_1[1] = 0;
  param_1[3] = 0;
  *param_1 = pcVar3;
  param_1[2] = iVar2 + 1;
  return;
}



void __cdecl FUN_100010df(undefined4 *param_1,short *param_2)

{
  short sVar1;
  int iVar2;
  short *psVar3;
  
  iVar2 = 0;
  psVar3 = (short *)&DAT_1001b1cc;
  if (param_2 != (short *)0x0) {
    psVar3 = param_2;
    do {
      sVar1 = *psVar3;
      psVar3 = psVar3 + 1;
    } while (sVar1 != 0);
    iVar2 = (int)psVar3 - (int)(param_2 + 1) >> 1;
    psVar3 = param_2;
  }
  param_1[1] = 0;
  param_1[3] = 0;
  *param_1 = psVar3;
  param_1[2] = iVar2 * 2 + 2;
  return;
}



void FUN_10001123(undefined4 param_1,int param_2,uint param_3,int param_4,int param_5,int param_6,
                 int param_7,undefined4 param_8,int *param_9)

{
  code *pcVar1;
  int iVar2;
  
  if (param_9 != (int *)0x0) {
    if (param_2 == 0) {
      *param_9 = 0;
    }
    else if (param_2 == 1) {
      if ((char)param_3 == '\0') {
        iVar2 = 0x100;
      }
      else {
        iVar2 = (param_3 & 0xff) + 1;
      }
      *param_9 = iVar2;
      param_9[2] = param_4;
      param_9[3] = param_5;
      param_9[4] = param_6;
      param_9[5] = param_7;
    }
    pcVar1 = (code *)param_9[0xc];
    if (pcVar1 != (code *)0x0) {
      iVar2 = param_9[0xd];
      _guard_check_icall();
      (*pcVar1)(param_1,param_2,param_3,param_4,param_5,param_6,param_7,param_8,iVar2);
    }
  }
  return;
}



uint __cdecl FUN_1000119b(int param_1,uint param_2,uint param_3)

{
  uint uVar1;
  
  uVar1 = 0;
  if (param_2 != 0 || param_3 != 0) {
    uVar1 = *(uint *)(param_1 + 0xc) & param_3;
    if ((*(uint *)(param_1 + 8) & param_2) != 0 || uVar1 != 0) {
      uVar1 = *(uint *)(param_1 + 0x10) & param_2;
      if ((uVar1 == *(uint *)(param_1 + 0x10)) &&
         ((*(uint *)(param_1 + 0x14) & param_3) == *(uint *)(param_1 + 0x14))) goto LAB_100011d3;
    }
    return uVar1 & 0xffffff00;
  }
LAB_100011d3:
  return CONCAT31((int3)(uVar1 >> 8),1);
}



void __cdecl
FUN_100011d7(int param_1,undefined4 *param_2,undefined4 param_3,undefined4 param_4,
            undefined4 param_5,undefined4 *param_6)

{
  ushort uVar1;
  undefined4 uVar2;
  uint local_14;
  undefined4 local_10;
  undefined4 local_c;
  undefined4 local_8;
  
  local_14 = (uint)(param_2 + -0x4008604) | 0xb000000;
  local_10 = *param_2;
  local_c = param_2[1];
  local_8 = param_2[2];
  uVar2 = *(undefined4 *)(param_1 + 4);
  param_6[1] = 0;
  *param_6 = uVar2;
  uVar1 = **(ushort **)(param_1 + 4);
  param_6[5] = 0;
  param_6[2] = (uint)uVar1;
  param_6[3] = 2;
  param_6[4] = param_2 + 3;
  param_6[6] = (uint)*(ushort *)(param_2 + 3);
  param_6[7] = 1;
  FUN_1000c428(*(undefined4 *)(param_1 + 0x18),*(undefined4 *)(param_1 + 0x1c),&local_14,param_3,
               param_4,param_5,param_6);
  return;
}



void __cdecl CountryTest(int param_1)

{
  undefined8 uVar1;
  
                    // 0x1260  7  CountryTest
  uVar1 = FUN_10019960(*(uint *)(param_1 + 0xb8),*(uint *)(param_1 + 0xbc),10,0);
  *(undefined8 *)(param_1 + 0xb8) = uVar1;
  *(undefined4 *)(param_1 + 0x4c) = 0;
  *(undefined4 *)(param_1 + 8) = 1;
  *(float *)(param_1 + 0x6c) = *(float *)(param_1 + 0x6c) + 0.1;
  *(undefined4 *)(param_1 + 0xe4) = 2;
  *(float *)(param_1 + 0x30) = *(float *)(param_1 + 0x30) - 0.06999;
  *(float *)(param_1 + 0xfc) = *(float *)(param_1 + 0xfc) + 19.0;
  *(float *)(param_1 + 0x108) = *(float *)(param_1 + 0x108) - 2.0;
  return;
}



float10 __cdecl GetPublicOrderEffect(int param_1)

{
  float fVar1;
  
                    // 0x1300  21  GetPublicOrderEffect
  fVar1 = *(float *)(param_1 + 0x60) / 135.0;
  return (float10)(((*(float *)(param_1 + 0x74) * 2.0) / (*(float *)(param_1 + 0x74) + 0.5)) * fVar1
                  * fVar1);
}



void __cdecl UpdatePublicOrder(int param_1,float param_2,float param_3)

{
  float fVar1;
  
                    // 0x1350  44  UpdatePublicOrder
  fVar1 = (1.0 - (*(float *)(param_1 + 0xa0) * *(float *)(param_1 + 0xa0) * 1.15 + param_2 +
                 *(float *)(param_1 + 0xa8) * *(float *)(param_1 + 0xa8) * 2.0)) +
          *(float *)(param_1 + 0x8c) * *(float *)(param_1 + 0x34) + param_3 / 100.0;
  *(float *)(param_1 + 0x30) = fVar1;
  if (fVar1 < 0.0) {
    *(undefined4 *)(param_1 + 0x30) = 0;
  }
  return;
}



void __cdecl SetDebugFunction(undefined4 param_1)

{
                    // 0x13d0  39  SetDebugFunction
  DAT_10024230 = param_1;
  return;
}



void __cdecl SetFloatRandFunction(undefined4 param_1)

{
                    // 0x13e0  41  SetFloatRandFunction
  DAT_1002422c = param_1;
  return;
}



void SetIntRandFunction(undefined4 param_1)

{
                    // 0x13f0  42  SetIntRandFunction
  DAT_10024228 = param_1;
  return;
}



void __cdecl DiseaseTest(int param_1)

{
  uint *puVar1;
  uint uVar2;
  undefined4 *******pppppppuVar3;
  
                    // 0x1400  17  DiseaseTest
  puVar1 = (uint *)(param_1 + 0x208);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + 57000;
  *(undefined4 *)(param_1 + 0xc) = 1;
  *(int *)(param_1 + 0x20c) = *(int *)(param_1 + 0x20c) + (uint)(0xffff2157 < uVar2);
  *(int *)(param_1 + 0x2b4) = *(int *)(param_1 + 0x2b4) + 0x29a;
  *(float *)(param_1 + 0x1d4) = *(float *)(param_1 + 0x1d4) + 0.34;
  *(int *)(param_1 + 0x29c) = *(int *)(param_1 + 0x29c) + 0x309;
  puVar1 = (uint *)(param_1 + 0x250);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + 0x5d;
  *(undefined4 *)(param_1 + 0x2b8) = 8;
  *(int *)(param_1 + 0x254) = *(int *)(param_1 + 0x254) + (uint)(0xffffffa2 < uVar2);
  *(float *)(param_1 + 0x138) = *(float *)(param_1 + 0x138) + 0.123;
  puVar1 = (uint *)(param_1 + 0x210);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + 0x43;
  *(undefined4 *)(param_1 + 0x1b4) = 0x3f000000;
  *(int *)(param_1 + 0x214) = *(int *)(param_1 + 0x214) + (uint)(0xffffffbc < uVar2);
  *(int *)(param_1 + 0x37c) = *(int *)(param_1 + 0x37c) + 2;
  *(float *)(param_1 + 0x368) = *(float *)(param_1 + 0x368) + 50.0;
  *(int *)(param_1 + 0x3dc) = *(int *)(param_1 + 0x3dc) + 1;
  puVar1 = (uint *)(param_1 + 0x478);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + 0x2b;
  *(undefined4 *)(param_1 + 0x2c4) = 1;
  *(int *)(param_1 + 0x47c) = *(int *)(param_1 + 0x47c) + (uint)(0xffffffd4 < uVar2);
  *(float *)(param_1 + 0x2d4) = *(float *)(param_1 + 0x2d4) + 19.0;
  *(int *)(param_1 + 0x4f8) = *(int *)(param_1 + 0x4f8) + 0xf5;
  *(int *)(param_1 + 0x510) = *(int *)(param_1 + 0x510) + 7;
  *(float *)(param_1 + 0x3d0) = *(float *)(param_1 + 0x3d0) + 1.0;
  *(float *)(param_1 + 0x4ec) = *(float *)(param_1 + 0x4ec) + 43.27;
  if ((*(byte *)(param_1 + 0x2cc) & 0x20) != 0) {
    pppppppuVar3 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar3,0x10020530);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)(pppppppuVar3);
    }
  }
  if ((*(byte *)(param_1 + 0x2cc) & 2) != 0) {
    pppppppuVar3 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar3,0x10020548);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)();
    }
  }
  if ((*(byte *)(param_1 + 0x2cc) & 8) != 0) {
    pppppppuVar3 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar3,0x1002055c);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)();
    }
  }
  *(uint *)(param_1 + 0x2cc) = *(uint *)(param_1 + 0x2cc) | 8;
  if ((*(byte *)(param_1 + 0x2cc) & 8) != 0) {
    pppppppuVar3 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar3,0x10020578);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)();
    }
  }
  pppppppuVar3 = (undefined4 *******)FUN_1000ae82(0x100);
  FUN_10002d60(pppppppuVar3,0x10020598);
  if (DAT_10024230 != (code *)0x0) {
    (*DAT_10024230)();
  }
  return;
}



void __cdecl SetEvoPoints(int param_1,int param_2)

{
  int iVar1;
  
                    // 0x1690  40  SetEvoPoints
  iVar1 = param_2 - *(int *)(param_1 + 4);
  *(int *)(param_1 + 0x1c4) = *(int *)(param_1 + 0x1c4) + iVar1;
  *(int *)(param_1 + 4) = *(int *)(param_1 + 4) + iVar1;
  return;
}



bool __cdecl CheckEvo(int param_1)

{
                    // 0x16b0  5  CheckEvo
  return *(int *)(param_1 + 4) == *(int *)(param_1 + 0x1c4);
}



void __cdecl SetTurn(int param_1,int param_2)

{
  int iVar1;
  
                    // 0x16d0  43  SetTurn
  iVar1 = param_2 - *(int *)(param_1 + 0x70);
  *(int *)(param_1 + 0x2c0) = *(int *)(param_1 + 0x2c0) + iVar1;
  *(int *)(param_1 + 0x70) = *(int *)(param_1 + 0x70) + iVar1;
  return;
}



bool __cdecl CheckTurn(int param_1)

{
                    // 0x16f0  6  CheckTurn
  return *(int *)(param_1 + 0x70) == *(int *)(param_1 + 0x2c0);
}



void __cdecl DiseasePrepareTotals(int param_1)

{
                    // 0x1710  15  DiseasePrepareTotals
  *(undefined4 *)(param_1 + 0x228) = 0;
  *(undefined4 *)(param_1 + 0x22c) = 0;
  *(undefined4 *)(param_1 + 0x230) = 0;
  *(undefined4 *)(param_1 + 0x234) = 0;
  *(undefined4 *)(param_1 + 0x210) = 0;
  *(undefined4 *)(param_1 + 0x214) = 0;
  *(undefined4 *)(param_1 + 0x238) = 0;
  *(undefined4 *)(param_1 + 0x23c) = 0;
  *(undefined4 *)(param_1 + 0x208) = 0;
  *(undefined4 *)(param_1 + 0x20c) = 0;
  *(undefined4 *)(param_1 + 0x218) = 0;
  *(undefined4 *)(param_1 + 0x21c) = 0;
  *(undefined4 *)(param_1 + 0x220) = 0;
  *(undefined4 *)(param_1 + 0x224) = 0;
  *(undefined4 *)(param_1 + 0x27c) = 0;
  *(undefined4 *)(param_1 + 0x278) = 0;
  *(undefined4 *)(param_1 + 0x270) = 0;
  *(undefined4 *)(param_1 + 0x2b0) = 0;
  *(undefined4 *)(param_1 + 0x2ac) = 0;
  *(undefined4 *)(param_1 + 0x2b4) = 0;
  *(undefined4 *)(param_1 + 600) = 0;
  *(undefined4 *)(param_1 + 0x25c) = 0;
  *(undefined4 *)(param_1 + 0x250) = 0;
  *(undefined4 *)(param_1 + 0x254) = 0;
  *(undefined4 *)(param_1 + 0x248) = 0;
  *(undefined4 *)(param_1 + 0x24c) = 0;
  *(undefined4 *)(param_1 + 0x240) = 0;
  *(undefined4 *)(param_1 + 0x244) = 0;
  *(undefined4 *)(param_1 + 0x40) = 0;
  *(undefined4 *)(param_1 + 0x328) = 0;
  *(undefined4 *)(param_1 + 0x2e0) = 0;
  *(undefined4 *)(param_1 + 0x2dc) = 0;
  *(undefined4 *)(param_1 + 0x2d8) = 0;
  *(undefined4 *)(param_1 + 0x370) = 0;
  return;
}



void __cdecl DiseaseUpdate(int param_1)

{
  int iVar1;
  float10 fVar2;
  float10 fVar3;
  float10 fVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  
                    // 0x1870  18  DiseaseUpdate
  if (*(int *)(param_1 + 0x2b8) == 9) {
    iVar1 = (*DAT_10024228)();
    fVar5 = 1.0 - *(float *)(param_1 + 0x18) / 150.0;
    fVar6 = 0.3;
    if (0.3 <= fVar5) {
      fVar6 = fVar5;
    }
    fVar5 = 0.2;
    if (0.2 <= *(float *)(param_1 + 0x54)) {
      fVar5 = *(float *)(param_1 + 0x54);
    }
    fVar8 = 1.0 - *(float *)(param_1 + 0x20) / 40.0;
    fVar9 = 0.1;
    if (0.1 <= fVar8) {
      fVar9 = fVar8;
    }
    *(float *)(param_1 + 0x124) =
         fVar6 * fVar5 * (float)iVar1 * *(float *)(param_1 + 0x120) *
                 (*(float *)(param_1 + 0x2ec) * 0.5 + 1.0) * fVar9 + *(float *)(param_1 + 0x124);
  }
  else {
    iVar1 = (*DAT_10024228)(0,5);
    fVar6 = 0.2;
    if (0.2 <= *(float *)(param_1 + 0x54)) {
      fVar6 = *(float *)(param_1 + 0x54);
    }
    *(float *)(param_1 + 0x124) =
         fVar6 * (float)iVar1 * *(float *)(param_1 + 0x120) + *(float *)(param_1 + 0x124);
  }
  if (*(float *)(param_1 + 0x124) <= 0.0 && *(float *)(param_1 + 0x124) != 0.0) {
    *(undefined4 *)(param_1 + 0x124) = 0;
  }
  fVar2 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar3 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar6 = *(float *)(param_1 + 0x14);
  fVar5 = *(float *)(param_1 + 0x1c);
  fVar9 = *(float *)(param_1 + 0x140) * (float)fVar2 * (fVar6 - *(float *)(param_1 + 0x10));
  if (fVar9 <= *(float *)(param_1 + 0x144)) {
    fVar9 = *(float *)(param_1 + 0x144);
  }
  fVar8 = *(float *)(param_1 + 0x148) * (float)fVar3 * (fVar5 - *(float *)(param_1 + 0x18));
  if (fVar8 <= *(float *)(param_1 + 0x14c)) {
    fVar8 = *(float *)(param_1 + 0x14c);
  }
  fVar9 = fVar9 + *(float *)(param_1 + 0x10);
  fVar7 = *(float *)(param_1 + 0x150) * (float)fVar4 *
          (*(float *)(param_1 + 0x24) - *(float *)(param_1 + 0x20));
  fVar8 = fVar8 + *(float *)(param_1 + 0x18);
  *(float *)(param_1 + 0x10) = fVar9;
  if (fVar7 <= *(float *)(param_1 + 0x154)) {
    fVar7 = *(float *)(param_1 + 0x154);
  }
  *(float *)(param_1 + 0x18) = fVar8;
  *(float *)(param_1 + 0x20) = fVar7 + *(float *)(param_1 + 0x20);
  if (*(float *)(param_1 + 0x24) <= 0.0 && *(float *)(param_1 + 0x24) != 0.0) {
    *(undefined4 *)(param_1 + 0x24) = 0;
  }
  if (fVar6 <= fVar9) {
    fVar9 = fVar6;
  }
  fVar6 = *(float *)(param_1 + 0x20);
  if (*(float *)(param_1 + 0x24) <= *(float *)(param_1 + 0x20)) {
    fVar6 = *(float *)(param_1 + 0x24);
  }
  iVar1 = *(int *)(param_1 + 0x2a4);
  if (fVar5 <= fVar8) {
    fVar8 = fVar5;
  }
  *(float *)(param_1 + 0x10) = fVar9;
  *(float *)(param_1 + 0x20) = fVar6;
  *(float *)(param_1 + 0x18) = fVar8;
  if ((iVar1 != -1) || (fVar6 <= 0.0)) {
    if (iVar1 < 1) goto LAB_10001ad3;
    *(undefined4 *)(param_1 + 0x20) = 0;
    iVar1 = iVar1 + -1;
  }
  else {
    *(undefined4 *)(param_1 + 0x20) = 0;
    if (*(int *)(param_1 + 0x2b8) == 8) {
      iVar1 = (*DAT_10024228)(2,3);
    }
    else {
      iVar1 = (*DAT_10024228)(2,6);
    }
  }
  *(int *)(param_1 + 0x2a4) = iVar1;
LAB_10001ad3:
  *(float *)(param_1 + 0x68) = *(float *)(param_1 + 0x20) + *(float *)(param_1 + 0x18);
  return;
}



void __cdecl DiseaseCountryUpdate(int param_1,int param_2,int param_3)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  uint uVar8;
  int iVar9;
  uint uVar10;
  int iVar11;
  uint uVar12;
  uint uVar13;
  uint uVar14;
  uint uVar15;
  uint uVar16;
  bool bVar17;
  bool bVar18;
  undefined4 uVar19;
  float fVar20;
  
                    // 0x1af0  8  DiseaseCountryUpdate
  uVar3 = *(uint *)(param_2 + 0x28);
  puVar1 = (uint *)(param_1 + 0x218);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x21c) =
       *(int *)(param_1 + 0x21c) + *(int *)(param_2 + 0x2c) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 8);
  puVar1 = (uint *)(param_1 + 0x220);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x224) =
       *(int *)(param_1 + 0x224) + *(int *)(param_3 + 0xc) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 0x10);
  puVar1 = (uint *)(param_1 + 0x210);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x214) =
       *(int *)(param_1 + 0x214) + *(int *)(param_3 + 0x14) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 0x10);
  uVar4 = *(uint *)(param_3 + 0x20);
  uVar12 = uVar3 + *(uint *)(param_3 + 0x20);
  iVar5 = *(int *)(param_3 + 0x14);
  iVar6 = *(int *)(param_3 + 0x24);
  puVar1 = (uint *)(param_1 + 0x208);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar12;
  *(int *)(param_1 + 0x20c) =
       *(int *)(param_1 + 0x20c) + iVar5 + iVar6 + (uint)CARRY4(uVar3,uVar4) +
       (uint)CARRY4(uVar2,uVar12);
  uVar3 = *(uint *)(param_3 + 0x18);
  puVar1 = (uint *)(param_1 + 0x228);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x22c) =
       *(int *)(param_1 + 0x22c) + *(int *)(param_3 + 0x1c) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_2 + 0x20);
  puVar1 = (uint *)(param_1 + 0x230);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x234) =
       *(int *)(param_1 + 0x234) + *(int *)(param_2 + 0x24) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_2 + 0x18);
  uVar4 = *(uint *)(param_2 + 0xb8);
  uVar13 = uVar3 - *(uint *)(param_2 + 0xb8);
  iVar5 = *(int *)(param_2 + 0x1c);
  iVar6 = *(int *)(param_2 + 0xbc);
  uVar12 = *(uint *)(param_3 + 0x10);
  uVar14 = uVar13 - *(uint *)(param_3 + 0x10);
  iVar7 = *(int *)(param_3 + 0x14);
  uVar8 = *(uint *)(param_3 + 0x20);
  uVar15 = uVar14 - *(uint *)(param_3 + 0x20);
  iVar9 = *(int *)(param_3 + 0x24);
  uVar10 = *(uint *)(param_2 + 0x28);
  uVar16 = uVar15 - *(uint *)(param_2 + 0x28);
  iVar11 = *(int *)(param_2 + 0x2c);
  puVar1 = (uint *)(param_1 + 0x238);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar16;
  *(int *)(param_1 + 0x23c) =
       *(int *)(param_1 + 0x23c) +
       ((((((((iVar5 - iVar6) - (uint)(uVar3 < uVar4)) - iVar7) - (uint)(uVar13 < uVar12)) - iVar9)
         - (uint)(uVar14 < uVar8)) - iVar11) - (uint)(uVar15 < uVar10)) + (uint)CARRY4(uVar2,uVar16)
  ;
  fVar20 = *(float *)(param_3 + 0x48) * *(float *)(param_2 + 0x34);
  if (*(int *)(param_1 + 0x2b8) == 7) {
    fVar20 = fVar20 * 1.1;
  }
  *(float *)(param_1 + 0x270) = *(float *)(param_1 + 0x270) + fVar20;
  *(float *)(param_1 + 0x40) = *(float *)(param_3 + 0x50) + *(float *)(param_1 + 0x40);
  *(float *)(param_1 + 0x278) = *(float *)(param_3 + 0x54) + *(float *)(param_1 + 0x278);
  *(float *)(param_1 + 0x27c) = *(float *)(param_2 + 0x30) + *(float *)(param_1 + 0x27c);
  fVar20 = *(float *)(param_3 + 0x58);
  uVar19 = 0;
  if (*(int *)(param_1 + 0x2b8) == 9) {
    bVar18 = fVar20 == 5.0;
    bVar17 = fVar20 < 5.0;
  }
  else {
    bVar18 = fVar20 == 3.0;
    bVar17 = fVar20 < 3.0;
  }
  if (!bVar17 && !bVar18) {
    *(undefined4 *)(param_1 + 0x284) = 1;
  }
  *(int *)(param_1 + 0x2ac) = *(int *)(param_1 + 0x2ac) + *(int *)(param_3 + 0xf8);
  *(int *)(param_1 + 0x2b4) = *(int *)(param_1 + 0x2b4) + *(int *)(param_3 + 0x100);
  *(int *)(param_1 + 0x2b0) = *(int *)(param_1 + 0x2b0) + *(int *)(param_3 + 0xfc);
  FUN_10019d60();
  fVar20 = (float)(double)CONCAT44(uVar19,fVar20) + *(float *)(param_1 + 0x2e0);
  *(float *)(param_1 + 0x2e0) = fVar20;
  FUN_10019d60();
  fVar20 = (float)(double)CONCAT44(uVar19,fVar20) + *(float *)(param_1 + 0x2dc);
  *(float *)(param_1 + 0x2dc) = fVar20;
  FUN_10019d60();
  *(float *)(param_1 + 0x2d8) = (float)(double)CONCAT44(uVar19,fVar20) + *(float *)(param_1 + 0x2d8)
  ;
  *(float *)(param_1 + 0x328) =
       *(float *)(param_3 + 0x150) * *(float *)(param_2 + 0x34) + *(float *)(param_1 + 0x328);
  *(int *)(param_1 + 0x370) = *(int *)(param_1 + 0x370) + *(int *)(param_2 + 0xe8);
  return;
}



void __cdecl DiseasePostCountryUpdate(int param_1,int param_2)

{
  int iVar1;
  float10 fVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  float fVar11;
  float fVar12;
  
                    // 0x1d00  11  DiseasePostCountryUpdate
  iVar1 = (*DAT_10024228)(0,100);
  if ((0.0 < *(float *)(param_1 + 0x274)) &&
     ((float)iVar1 <
      (float)(1 < *(int *)(param_1 + 0x160)) * *(float *)(param_1 + 0x54) * 60.0 + 4.0)) {
    *(float *)(param_1 + 0x280) = *(float *)(param_1 + 0x280) + 1.0;
  }
  fVar11 = *(float *)(param_1 + 0x270) / (float)param_2 + *(float *)(param_1 + 0x280);
  fVar12 = 100.0;
  if (fVar11 <= 100.0) {
    fVar12 = fVar11;
  }
  fVar2 = FUN_1001a2d0((double)fVar12);
  fVar12 = (float)param_2;
  *(float *)(param_1 + 0x270) = (float)fVar2;
  *(float *)(param_1 + 0x278) = *(float *)(param_1 + 0x278) / fVar12;
  *(float *)(param_1 + 0x27c) = *(float *)(param_1 + 0x27c) / fVar12;
  fVar11 = *(float *)(param_1 + 0x328) / fVar12 + *(float *)(param_1 + 0x368);
  fVar12 = 100.0;
  if (fVar11 <= 100.0) {
    fVar12 = fVar11;
  }
  auVar3._0_8_ = (double)fVar12;
  auVar3._8_8_ = 0;
  fVar2 = FUN_1001a2d0(auVar3._0_8_);
  *(float *)(param_1 + 0x328) = (float)fVar2;
  FUN_10019d60();
  auVar4._4_12_ = auVar3._4_12_;
  auVar4._0_4_ = (float)auVar3._0_8_;
  auVar3 = auVar4;
  FUN_10019d60();
  auVar5._4_12_ = auVar3._4_12_;
  auVar5._0_4_ = (float)auVar3._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x54) = auVar5._0_4_;
  FUN_10019d60();
  auVar6._4_12_ = auVar5._4_12_;
  auVar6._0_4_ = (float)auVar5._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x28c) = auVar6._0_4_;
  FUN_10019d60();
  auVar7._4_12_ = auVar6._4_12_;
  auVar7._0_4_ = (float)auVar6._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x298) = auVar7._0_4_;
  FUN_10019d60();
  auVar8._4_12_ = auVar7._4_12_;
  auVar8._0_4_ = (float)auVar7._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x290) = auVar8._0_4_;
  FUN_10019d60();
  auVar9._4_12_ = auVar8._4_12_;
  auVar9._0_4_ = (float)auVar8._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x294) = auVar9._0_4_;
  FUN_10019d60();
  auVar10._4_12_ = auVar9._4_12_;
  auVar10._0_4_ = (float)auVar9._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x58) = auVar10._0_4_;
  if (*(int *)(param_1 + 0x2b8) == 9) {
    FUN_10019d60();
    fVar12 = (float)auVar10._0_8_;
    *(float *)(param_1 + 0x2ec) = *(float *)(param_1 + 0x2dc) / fVar12;
    *(float *)(param_1 + 0x2e8) = *(float *)(param_1 + 0x2d8) / fVar12;
    *(float *)(param_1 + 0x2f0) = *(float *)(param_1 + 0x2e0) / fVar12;
  }
  if (0.0 < *(float *)(param_1 + 0x28)) {
    *(float *)(param_1 + 0x44) = *(float *)(param_1 + 0x3c) / *(float *)(param_1 + 0x28);
    return;
  }
  *(undefined4 *)(param_1 + 0x44) = 0;
  return;
}



void __cdecl AddEvoPoints(int param_1,int param_2)

{
                    // 0x1fa0  1  AddEvoPoints
  *(int *)(param_1 + 4) = *(int *)(param_1 + 4) + param_2;
  *(int *)(param_1 + 0x1c4) = *(int *)(param_1 + 0x1c4) + param_2;
  return;
}



void __cdecl DiseasePostLocalUpdate(int param_1)

{
  int iVar1;
  void *extraout_ECX;
  float10 fVar2;
  float fVar3;
  float fVar4;
  float fVar5;
  double dVar6;
  double dVar7;
  undefined1 auVar9 [16];
  float fVar10;
  float local_58;
  float local_54;
  undefined1 auVar8 [16];
  
                    // 0x1fc0  13  DiseasePostLocalUpdate
  fVar5 = 0.0;
  if (0.0 <= *(float *)(param_1 + 0x40)) {
    fVar5 = *(float *)(param_1 + 0x40);
  }
  iVar1 = *(int *)(param_1 + 0x2b8);
  *(float *)(param_1 + 0x40) = fVar5;
  *(float *)(param_1 + 0x3c) = fVar5 + *(float *)(param_1 + 0x3c);
  fVar3 = *(float *)(param_1 + 0x34);
  if (iVar1 == 9) {
    if ((0 < *(int *)(param_1 + 0x160)) || (0.0 <= fVar3)) {
      if ((*(int *)(param_1 + 0x160) < 2) && (fVar3 < 0.0)) {
        fVar3 = fVar3 * 0.5;
      }
    }
    else {
      fVar3 = fVar3 * 0.25;
    }
    *(float *)(param_1 + 0x38) = fVar5 * fVar3 + *(float *)(param_1 + 0x38);
  }
  else {
    *(float *)(param_1 + 0x38) = fVar3 * fVar5 + *(float *)(param_1 + 0x38);
  }
  local_58 = 1.0;
  *(float *)(param_1 + 0x28) =
       *(float *)(param_1 + 0x30) * *(float *)(param_1 + 0x2c) + *(float *)(param_1 + 0x38);
  if (iVar1 == 3) {
    local_58 = 0.1;
  }
  fVar5 = *(float *)(param_1 + 0x5c);
  local_54 = 100.0;
  fVar3 = (float)(200 - *(int *)(param_1 + 100));
  auVar8 = ZEXT416((uint)fVar3);
  if (fVar3 <= fVar5) goto LAB_10002211;
  if (iVar1 == 7) {
    FUN_10019d60();
    dVar6 = auVar8._0_8_ * 2e-08 * ((double)*(float *)(param_1 + 0x18) / 100.0 + 1.0) +
            (double)(*(float *)(param_1 + 0x54) * *(float *)(param_1 + 0x18)) / 200.0;
LAB_100021d7:
    fVar3 = (float)dVar6;
  }
  else {
    if (iVar1 == 8) {
      dVar7 = (double)*(float *)(param_1 + 0x1b0) * 1.5e-08;
      dVar6 = ((double)*(float *)(param_1 + 0x18) / 100.0 + 1.0) * dVar7;
      FUN_10019d60();
      dVar6 = dVar6 + dVar7 * 5e-09;
      goto LAB_100021d7;
    }
    if (iVar1 != 9) {
      dVar6 = (double)*(float *)(param_1 + 0x18) / 50.0 + 1.0;
      dVar7 = dVar6;
      FUN_10019d60();
      dVar6 = dVar6 * dVar7 * 2e-08;
      goto LAB_100021d7;
    }
    FUN_10019d60();
    fVar3 = (float)auVar8._0_8_ * 1.5e-08 * (*(float *)(param_1 + 0x18) / 100.0 + 1.0);
  }
  fVar4 = *(float *)(param_1 + 0x60) + fVar3 * local_58;
  *(float *)(param_1 + 0x60) = fVar4;
  if (fVar4 < 0.0) {
    *(undefined4 *)(param_1 + 0x60) = 0;
  }
  fVar5 = fVar5 + fVar3 * local_58;
  auVar8 = ZEXT416((uint)fVar5);
  *(float *)(param_1 + 0x5c) = fVar5;
LAB_10002211:
  fVar5 = *(float *)(param_1 + 0x1a8);
  fVar3 = *(float *)(param_1 + 0x3b8);
  fVar10 = fVar5 * fVar3;
  fVar4 = fVar3;
  if (((fVar10 <= fVar3) ||
      (auVar8 = ZEXT416((uint)(fVar5 - 1.0)), fVar4 = fVar10, fVar3 < fVar5 - 1.0)) ||
     (fVar4 = fVar3, fVar10 <= fVar3)) {
    *(float *)(param_1 + 0x1a8) = fVar5 - fVar4;
  }
  else {
    fVar5 = (fVar5 - 1.0) / fVar5;
    auVar8 = ZEXT416((uint)fVar5);
    *(float *)(param_1 + 0x1a8) = 1.0 - (fVar3 - fVar5);
  }
  *(undefined4 *)(param_1 + 0x3b8) = 0;
  if (iVar1 == 7) {
    auVar8._0_12_ = ZEXT812(0x42a00000);
    auVar8._12_4_ = 0;
    local_54 = 80.0;
  }
  local_58 = 0.0;
  if (iVar1 != 8) {
    FUN_10019d60();
    auVar9._4_12_ = auVar8._4_12_;
    auVar9._0_4_ = (float)auVar8._0_8_ * local_54;
    auVar8 = auVar9;
    FUN_10019d60();
    fVar5 = auVar9._0_4_ / (float)auVar8._0_8_;
    dVar6 = (double)fVar5;
    if (0.0 <= fVar5) {
      fVar2 = FUN_1001a2d0(dVar6 + 0.5);
    }
    else {
      fVar2 = FUN_10015ac0(dVar6 - 0.5);
    }
    local_58 = (float)fVar2;
    auVar8 = ZEXT416((uint)local_58);
  }
  iVar1 = (*DAT_10024228)(0,100);
  FUN_10019d60();
  dVar6 = (double)(float)auVar8._0_8_;
  FUN_1001a040(extraout_ECX);
  fVar2 = (float10)(*DAT_1002422c)(0,((float)dVar6 + 2.0) * 0.5);
  if (iVar1 < 0x1e) {
    dVar6 = (double)(float)fVar2;
    if (0.0 <= (float)fVar2) {
      fVar2 = FUN_1001a2d0(dVar6 + 0.5);
    }
    else {
      fVar2 = FUN_10015ac0(dVar6 - 0.5);
    }
    fVar5 = 0.0;
    if (0.0 <= (float)fVar2) {
      fVar5 = (float)fVar2;
    }
  }
  else {
    fVar5 = 0.0;
  }
  fVar3 = *(float *)(param_1 + 0x60);
  if (fVar3 <= fVar5) {
    *(undefined4 *)(param_1 + 0x60) = 0;
  }
  else {
    *(float *)(param_1 + 0x60) = fVar3 - fVar5;
    fVar3 = fVar5;
  }
  *(int *)(param_1 + 4) = *(int *)(param_1 + 4) + (int)(fVar3 + local_58);
  *(int *)(param_1 + 0x1c4) = *(int *)(param_1 + 0x1c4) + (int)(fVar3 + local_58);
  if (*(int *)(param_1 + 0xe4) == 0) {
    if ((*(float *)(param_1 + 0x28) <= *(float *)(param_1 + 0x3c)) ||
       (*(int *)(param_1 + 0xe8) != 0)) {
      *(undefined4 *)(param_1 + 0xe4) = 1;
      return;
    }
  }
  else if ((*(float *)(param_1 + 0x3c) <= *(float *)(param_1 + 0x28) &&
            *(float *)(param_1 + 0x28) != *(float *)(param_1 + 0x3c)) &&
          (*(int *)(param_1 + 0xe8) == 0)) {
    *(undefined4 *)(param_1 + 0xe4) = 0;
  }
  return;
}



int __cdecl GetGeneticDriftCost(int param_1,int param_2)

{
  float10 fVar1;
  float fVar2;
  
                    // 0x24a0  20  GetGeneticDriftCost
  if (0.0 < *(float *)(param_1 + 0xa0)) {
    fVar2 = *(float *)(param_1 + 0x58);
    if (*(int *)(param_1 + 0x2b8) == 9) {
      fVar2 = *(float *)(param_1 + 0x2ec);
    }
    fVar2 = fVar2 + *(float *)(param_1 + 0x54);
    fVar1 = FUN_1001a2d0((double)((fVar2 * fVar2 + 1.0) * (float)param_2 *
                                 *(float *)(param_1 + 0xa4)));
    return (int)fVar1;
  }
  return param_2;
}



void __cdecl DiseaseInitialise(int param_1)

{
  undefined4 *******pppppppuVar1;
  int iVar2;
  ulonglong uVar3;
  
                    // 0x2540  10  DiseaseInitialise
  iVar2 = *(int *)(param_1 + 0x160);
  *(undefined4 *)(param_1 + 0xa4) = 0x3f800000;
  if (iVar2 == 0) {
    *(int *)(param_1 + 0x1e0) = *(int *)(param_1 + 0x1e0) + 3;
    *(int *)(param_1 + 0x344) = *(int *)(param_1 + 0x344) + -1;
    *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 5.0;
    *(undefined4 *)(param_1 + 0x60) = 0x41d80000;
    *(undefined4 *)(param_1 + 0x164) = 0x3f800000;
    *(undefined4 *)(param_1 + 0x1b4) = 0x3fcccccd;
    *(float *)(param_1 + 0xf0) = *(float *)(param_1 + 0xf0) + 0.4;
    *(float *)(param_1 + 0xf4) = *(float *)(param_1 + 0xf4) + 0.2;
    *(float *)(param_1 + 0xf8) = *(float *)(param_1 + 0xf8) + 0.1;
    *(float *)(param_1 + 0xfc) = *(float *)(param_1 + 0xfc) + 0.1;
    *(float *)(param_1 + 0x100) = *(float *)(param_1 + 0x100) + 0.3;
    *(float *)(param_1 + 0x104) = *(float *)(param_1 + 0x104) + 0.5;
    *(float *)(param_1 + 0x108) = *(float *)(param_1 + 0x108) + 0.1;
    *(float *)(param_1 + 0x10c) = *(float *)(param_1 + 0x10c) + 0.1;
    *(float *)(param_1 + 0x2c) = *(float *)(param_1 + 0x2c) * 0.29 + *(float *)(param_1 + 0x2c);
    *(float *)(param_1 + 0x110) = *(float *)(param_1 + 0x110) + 1.0;
    *(float *)(param_1 + 0x114) = *(float *)(param_1 + 0x114) + 1.5;
    *(float *)(param_1 + 0x118) = *(float *)(param_1 + 0x118) + 1.0;
    *(float *)(param_1 + 0x35c) = *(float *)(param_1 + 0x35c) * 0.67;
    *(float *)(param_1 + 0x30c) = *(float *)(param_1 + 0x30c) + 0.1;
    *(float *)(param_1 + 0x300) = *(float *)(param_1 + 0x300) + 1.0;
    *(float *)(param_1 + 800) = *(float *)(param_1 + 800) * 1.15;
    *(int *)(param_1 + 0x3a4) = (int)((double)*(int *)(param_1 + 0x3a4) * 1.2);
    FUN_10019d60();
  }
  else {
    if (iVar2 == 1) {
      *(int *)(param_1 + 0x1e0) = *(int *)(param_1 + 0x1e0) + 1;
      *(undefined4 *)(param_1 + 0x60) = 0x41b80000;
      *(undefined4 *)(param_1 + 0x164) = 0x40800000;
      *(undefined4 *)(param_1 + 0x1b4) = 0x3f666666;
      *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 1.0;
      *(float *)(param_1 + 0x35c) = *(float *)(param_1 + 0x35c) * 0.82;
      *(int *)(param_1 + 0x3a4) = (int)((double)*(int *)(param_1 + 0x3a4) * 1.08);
      goto LAB_10002aa3;
    }
    if (iVar2 == 2) {
      *(int *)(param_1 + 0x344) = *(int *)(param_1 + 0x344) + 2;
      *(undefined4 *)(param_1 + 0x60) = 0x41a00000;
      *(undefined4 *)(param_1 + 0x164) = 0x41200000;
      *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 1.0;
      *(undefined4 *)(param_1 + 0x1b4) = 0x3f400000;
      *(float *)(param_1 + 0xf0) = *(float *)(param_1 + 0xf0) - 0.15;
      *(float *)(param_1 + 0xf4) = *(float *)(param_1 + 0xf4) - 0.3;
      *(float *)(param_1 + 0xf8) = *(float *)(param_1 + 0xf8) - 0.2;
      *(float *)(param_1 + 0xfc) = *(float *)(param_1 + 0xfc) - 0.2;
      *(float *)(param_1 + 0x100) = *(float *)(param_1 + 0x100) - 0.1;
      *(float *)(param_1 + 0x104) = *(float *)(param_1 + 0x104) - 0.1;
      *(float *)(param_1 + 0x108) = *(float *)(param_1 + 0x108) - 0.2;
      *(float *)(param_1 + 0x10c) = *(float *)(param_1 + 0x10c) - 0.2;
      *(float *)(param_1 + 0x2c) = *(float *)(param_1 + 0x2c) - *(float *)(param_1 + 0x2c) * 0.24;
      *(float *)(param_1 + 0x35c) = *(float *)(param_1 + 0x35c) * 1.15;
      FUN_10019d60();
    }
    else {
      if (iVar2 != 3) {
        pppppppuVar1 = (undefined4 *******)FUN_1000ae82(0x100);
        FUN_10002d60(pppppppuVar1,0x100205fc);
        if (DAT_10024230 != (code *)0x0) {
          (*DAT_10024230)(pppppppuVar1);
        }
        goto LAB_10002aa3;
      }
      *(int *)(param_1 + 0x344) = *(int *)(param_1 + 0x344) + 4;
      *(undefined4 *)(param_1 + 0x60) = 0x41980000;
      *(undefined4 *)(param_1 + 0x164) = 0x41600000;
      *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 1.0;
      *(undefined4 *)(param_1 + 0x1b4) = 0x3f000000;
      *(undefined4 *)(param_1 + 0xa0) = 0x3f800000;
      *(float *)(param_1 + 0xf0) = *(float *)(param_1 + 0xf0) - 0.17;
      *(float *)(param_1 + 0xf4) = *(float *)(param_1 + 0xf4) - 0.3;
      *(float *)(param_1 + 0xf8) = *(float *)(param_1 + 0xf8) - 0.2;
      *(float *)(param_1 + 0xfc) = *(float *)(param_1 + 0xfc) - 0.2;
      *(float *)(param_1 + 0x100) = *(float *)(param_1 + 0x100) - 0.1;
      *(float *)(param_1 + 0x104) = *(float *)(param_1 + 0x104) - 0.1;
      *(float *)(param_1 + 0x108) = *(float *)(param_1 + 0x108) - 0.2;
      *(float *)(param_1 + 0x10c) = *(float *)(param_1 + 0x10c) - 0.2;
      *(float *)(param_1 + 0x2c) = *(float *)(param_1 + 0x2c) - *(float *)(param_1 + 0x2c) * 0.24;
      *(float *)(param_1 + 0x35c) = *(float *)(param_1 + 0x35c) * 1.4;
      *(int *)(param_1 + 0x3a4) = (int)((double)*(int *)(param_1 + 0x3a4) * 0.85);
      FUN_10019d60();
    }
  }
  uVar3 = FUN_10019c0f();
  *(ulonglong *)(param_1 + 0x478) = uVar3;
LAB_10002aa3:
  pppppppuVar1 = (undefined4 *******)FUN_1000ae82(0x100);
  FUN_10002d60(pppppppuVar1,0x10020614);
  if (DAT_10024230 != (code *)0x0) {
    (*DAT_10024230)();
  }
  *(float *)(param_1 + 0x2c) =
       *(float *)(param_1 + 0x2c) * *(float *)(param_1 + 0x158) + *(float *)(param_1 + 0x2c);
  *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x15c) + *(float *)(param_1 + 0x60);
  if ((*(int *)(param_1 + 0x2b8) == 2) && (*(int *)(param_1 + 0x160) == 0)) {
    *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 3.0;
    *(float *)(param_1 + 0x110) = *(float *)(param_1 + 0x110) + 15.0;
  }
  if (*(int *)(param_1 + 0x2b8) == 8) {
    iVar2 = (*DAT_10024228)(1,10);
    *(int *)(param_1 + 0x17c) = iVar2 + 0x23;
  }
  iVar2 = *(int *)(param_1 + 0x2b8);
  if (iVar2 == 0xb) {
    *(undefined4 *)(param_1 + 0x14) = 0;
    *(undefined4 *)(param_1 + 0x1c8) = 0x40e00000;
    *(undefined4 *)(param_1 + 0x1d4) = 0x42a00000;
  }
  if (iVar2 == 7) {
    if (*(int *)(param_1 + 0x160) == 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) + 5.0;
      *(float *)(param_1 + 0xf0) = *(float *)(param_1 + 0xf0) + 0.1;
      *(float *)(param_1 + 0x104) = *(float *)(param_1 + 0x104) + 0.2;
      *(float *)(param_1 + 0x14) = *(float *)(param_1 + 0x14) + 2.0;
      *(float *)(param_1 + 500) = *(float *)(param_1 + 500) + 1.0;
    }
    else if (1 < *(int *)(param_1 + 0x160)) {
      *(float *)(param_1 + 0x1c) = *(float *)(param_1 + 0x1c) + 2.0;
    }
  }
  if ((*(byte *)(param_1 + 0x2cc) & 1) != 0) {
    *(float *)(param_1 + 0x34) = *(float *)(param_1 + 0x34) + 1.0;
  }
  switch(iVar2) {
  case 1:
    *(undefined4 *)(param_1 + 0xcc) = 3;
    break;
  default:
    *(undefined4 *)(param_1 + 0xcc) = 0xfffffffe;
    break;
  case 7:
    *(undefined4 *)(param_1 + 0xcc) = 6;
    break;
  case 8:
    *(undefined4 *)(param_1 + 0xcc) = 7;
    break;
  case 9:
    *(undefined4 *)(param_1 + 0xcc) = 4;
  }
  *(undefined4 *)(param_1 + 0xd4) = *(undefined4 *)(param_1 + 0xcc);
  *(undefined4 *)(param_1 + 0xdc) = *(undefined4 *)(param_1 + 0xcc);
  *(uint *)(param_1 + 0xd0) = (uint)(*(int *)(param_1 + 0x160) != 0);
  if (*(int *)(param_1 + 0x160) == 1) {
    *(undefined4 *)(param_1 + 0xd0) = 0;
  }
  if (*(int *)(param_1 + 0x1ec) != 0) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  if (iVar2 == 1) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  if (iVar2 == 7) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  if (iVar2 == 8) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  if (iVar2 == 9) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  if (iVar2 == 0xb) {
    *(undefined4 *)(param_1 + 0xd0) = 1;
  }
  *(undefined4 *)(param_1 + 0xd8) = *(undefined4 *)(param_1 + 0xd0);
  *(undefined4 *)(param_1 + 0xe0) = *(undefined4 *)(param_1 + 0xd0);
  return;
}



undefined * FUN_10002d50(void)

{
  return &DAT_10024220;
}



int __cdecl FUN_10002d60(undefined4 *******param_1,int param_2)

{
  uint *puVar1;
  int iVar2;
  int *piVar3;
  undefined1 *puVar4;
  
  puVar4 = &stack0x0000000c;
  piVar3 = (int *)0x0;
  iVar2 = -1;
  puVar1 = (uint *)FUN_10002d50();
  iVar2 = FUN_1000dd48(*puVar1 | 1,puVar1[1],param_1,iVar2,param_2,piVar3,puVar4);
  if (iVar2 < 0) {
    iVar2 = -1;
  }
  return iVar2;
}



void __cdecl DiseaseUpdate_Vampire(int param_1)

{
  float fVar1;
  int iVar2;
  float10 fVar3;
  float10 fVar4;
  float10 fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  
                    // 0x2da0  19  DiseaseUpdate_Vampire
  iVar2 = (*DAT_10024228)(0,5);
  fVar6 = 0.2;
  if (0.2 <= *(float *)(param_1 + 0x54)) {
    fVar6 = *(float *)(param_1 + 0x54);
  }
  fVar6 = fVar6 * (float)iVar2 * *(float *)(param_1 + 0x120) + *(float *)(param_1 + 0x124);
  *(float *)(param_1 + 0x124) = fVar6;
  if (fVar6 < 0.0) {
    *(undefined4 *)(param_1 + 0x124) = 0;
  }
  fVar3 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar5 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar6 = *(float *)(param_1 + 0x14);
  fVar1 = *(float *)(param_1 + 0x1c);
  fVar8 = *(float *)(param_1 + 0x140) * (float)fVar3 * (fVar6 - *(float *)(param_1 + 0x10));
  if (fVar8 <= *(float *)(param_1 + 0x144)) {
    fVar8 = *(float *)(param_1 + 0x144);
  }
  fVar9 = *(float *)(param_1 + 0x148) * (float)fVar4 * (fVar1 - *(float *)(param_1 + 0x18));
  if (fVar9 <= *(float *)(param_1 + 0x14c)) {
    fVar9 = *(float *)(param_1 + 0x14c);
  }
  fVar8 = fVar8 + *(float *)(param_1 + 0x10);
  fVar7 = *(float *)(param_1 + 0x150) * (float)fVar5 *
          (*(float *)(param_1 + 0x24) - *(float *)(param_1 + 0x20));
  fVar9 = fVar9 + *(float *)(param_1 + 0x18);
  *(float *)(param_1 + 0x10) = fVar8;
  if (fVar7 <= *(float *)(param_1 + 0x154)) {
    fVar7 = *(float *)(param_1 + 0x154);
  }
  *(float *)(param_1 + 0x18) = fVar9;
  *(float *)(param_1 + 0x20) = fVar7 + *(float *)(param_1 + 0x20);
  if (*(float *)(param_1 + 0x24) <= 0.0 && *(float *)(param_1 + 0x24) != 0.0) {
    *(undefined4 *)(param_1 + 0x24) = 0;
  }
  if (fVar6 <= fVar8) {
    fVar8 = fVar6;
  }
  fVar6 = *(float *)(param_1 + 0x20);
  if (*(float *)(param_1 + 0x24) <= *(float *)(param_1 + 0x20)) {
    fVar6 = *(float *)(param_1 + 0x24);
  }
  iVar2 = *(int *)(param_1 + 0x2a4);
  if (fVar1 <= fVar9) {
    fVar9 = fVar1;
  }
  *(float *)(param_1 + 0x10) = fVar8;
  *(float *)(param_1 + 0x20) = fVar6;
  *(float *)(param_1 + 0x18) = fVar9;
  if ((iVar2 != -1) || (fVar6 <= 0.0)) {
    if (iVar2 < 1) goto LAB_10002f3d;
    *(undefined4 *)(param_1 + 0x20) = 0;
    iVar2 = iVar2 + -1;
  }
  else {
    *(undefined4 *)(param_1 + 0x20) = 0;
    iVar2 = (*DAT_10024228)(2,3);
  }
  *(int *)(param_1 + 0x2a4) = iVar2;
LAB_10002f3d:
  *(float *)(param_1 + 0x68) = *(float *)(param_1 + 0x20) + *(float *)(param_1 + 0x18);
  return;
}



void __cdecl DiseasePrepareTotals_Vampire(int param_1)

{
  ulonglong uVar1;
  
                    // 0x2f60  16  DiseasePrepareTotals_Vampire
  *(undefined4 *)(param_1 + 0x468) = 0;
  uVar1 = FUN_10019a2e();
  *(ulonglong *)(param_1 + 0x228) = uVar1;
  *(ulonglong *)(param_1 + 0x230) = uVar1;
  *(ulonglong *)(param_1 + 0x210) = uVar1;
  *(ulonglong *)(param_1 + 0x238) = uVar1;
  *(ulonglong *)(param_1 + 0x208) = uVar1;
  *(ulonglong *)(param_1 + 0x218) = uVar1;
  *(ulonglong *)(param_1 + 0x220) = uVar1;
  *(undefined4 *)(param_1 + 0x27c) = 0;
  *(undefined4 *)(param_1 + 0x278) = 0;
  *(undefined4 *)(param_1 + 0x270) = 0;
  *(undefined4 *)(param_1 + 0x2b0) = 0;
  *(undefined4 *)(param_1 + 0x2ac) = 0;
  *(undefined4 *)(param_1 + 0x2b4) = 0;
  *(undefined4 *)(param_1 + 600) = 0;
  *(undefined4 *)(param_1 + 0x25c) = 0;
  *(undefined4 *)(param_1 + 0x250) = 0;
  *(undefined4 *)(param_1 + 0x254) = 0;
  *(undefined4 *)(param_1 + 0x248) = 0;
  *(undefined4 *)(param_1 + 0x24c) = 0;
  *(undefined4 *)(param_1 + 0x240) = 0;
  *(undefined4 *)(param_1 + 0x244) = 0;
  *(undefined4 *)(param_1 + 0x40) = 0;
  return;
}



void __cdecl DiseaseCountryUpdate_Vampire(int param_1,int param_2,int param_3)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  uint uVar7;
  int iVar8;
  uint uVar9;
  int iVar10;
  int iVar11;
  uint uVar12;
  uint uVar13;
  uint uVar14;
  uint uVar15;
  uint uVar16;
  
                    // 0x3070  9  DiseaseCountryUpdate_Vampire
  uVar3 = *(uint *)(param_2 + 0x28);
  puVar1 = (uint *)(param_1 + 0x218);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x21c) =
       *(int *)(param_1 + 0x21c) + *(int *)(param_2 + 0x2c) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 8);
  puVar1 = (uint *)(param_1 + 0x220);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x224) =
       *(int *)(param_1 + 0x224) + *(int *)(param_3 + 0xc) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 0x10);
  puVar1 = (uint *)(param_1 + 0x210);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x214) =
       *(int *)(param_1 + 0x214) + *(int *)(param_3 + 0x14) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_3 + 0x10);
  uVar4 = *(uint *)(param_3 + 0x20);
  uVar12 = uVar3 + *(uint *)(param_3 + 0x20);
  iVar5 = *(int *)(param_3 + 0x14);
  iVar11 = *(int *)(param_3 + 0x24);
  puVar1 = (uint *)(param_1 + 0x208);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar12;
  *(int *)(param_1 + 0x20c) =
       *(int *)(param_1 + 0x20c) + iVar5 + iVar11 + (uint)CARRY4(uVar3,uVar4) +
       (uint)CARRY4(uVar2,uVar12);
  uVar3 = *(uint *)(param_3 + 0x18);
  puVar1 = (uint *)(param_1 + 0x228);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x22c) =
       *(int *)(param_1 + 0x22c) + *(int *)(param_3 + 0x1c) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_2 + 0x20);
  puVar1 = (uint *)(param_1 + 0x230);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar3;
  *(int *)(param_1 + 0x234) =
       *(int *)(param_1 + 0x234) + *(int *)(param_2 + 0x24) + (uint)CARRY4(uVar2,uVar3);
  uVar3 = *(uint *)(param_2 + 0x18);
  uVar4 = *(uint *)(param_2 + 0xb8);
  uVar13 = uVar3 - *(uint *)(param_2 + 0xb8);
  iVar5 = *(int *)(param_2 + 0x1c);
  iVar11 = *(int *)(param_2 + 0xbc);
  uVar12 = *(uint *)(param_3 + 0x10);
  uVar14 = uVar13 - *(uint *)(param_3 + 0x10);
  iVar6 = *(int *)(param_3 + 0x14);
  uVar7 = *(uint *)(param_3 + 0x20);
  uVar15 = uVar14 - *(uint *)(param_3 + 0x20);
  iVar8 = *(int *)(param_3 + 0x24);
  uVar9 = *(uint *)(param_2 + 0x28);
  uVar16 = uVar15 - *(uint *)(param_2 + 0x28);
  iVar10 = *(int *)(param_2 + 0x2c);
  puVar1 = (uint *)(param_1 + 0x238);
  uVar2 = *puVar1;
  *puVar1 = *puVar1 + uVar16;
  *(int *)(param_1 + 0x23c) =
       *(int *)(param_1 + 0x23c) +
       ((((((((iVar5 - iVar11) - (uint)(uVar3 < uVar4)) - iVar6) - (uint)(uVar13 < uVar12)) - iVar8)
         - (uint)(uVar14 < uVar7)) - iVar10) - (uint)(uVar15 < uVar9)) + (uint)CARRY4(uVar2,uVar16);
  *(float *)(param_1 + 0x468) =
       *(float *)(param_3 + 0x1d4) * *(float *)(param_2 + 0x34) + *(float *)(param_1 + 0x468);
  *(float *)(param_1 + 0x270) =
       *(float *)(param_3 + 0x48) * *(float *)(param_2 + 0x34) + *(float *)(param_1 + 0x270);
  *(float *)(param_1 + 0x40) = *(float *)(param_3 + 0x50) + *(float *)(param_1 + 0x40);
  *(float *)(param_1 + 0x278) = *(float *)(param_3 + 0x54) + *(float *)(param_1 + 0x278);
  *(float *)(param_1 + 0x27c) = *(float *)(param_2 + 0x30) + *(float *)(param_1 + 0x27c);
  if (3.0 < *(float *)(param_3 + 0x58)) {
    uVar2 = (uint)CARRY4(*(uint *)(param_3 + 0x10),*(uint *)(param_3 + 0x20));
    iVar5 = *(int *)(param_3 + 0x14) + *(int *)(param_3 + 0x24);
    iVar11 = iVar5 + uVar2;
    if ((-1 < iVar11) &&
       ((iVar11 != 0 &&
         SCARRY4(*(int *)(param_3 + 0x14),*(int *)(param_3 + 0x24)) == SCARRY4(iVar5,uVar2) ||
        (*(uint *)(param_3 + 0x10) + *(uint *)(param_3 + 0x20) != 0)))) {
      *(undefined4 *)(param_1 + 0x284) = 1;
    }
  }
  *(int *)(param_1 + 0x2ac) = *(int *)(param_1 + 0x2ac) + *(int *)(param_3 + 0xf8);
  *(int *)(param_1 + 0x2b4) = *(int *)(param_1 + 0x2b4) + *(int *)(param_3 + 0x100);
  *(int *)(param_1 + 0x2b0) = *(int *)(param_1 + 0x2b0) + *(int *)(param_3 + 0xfc);
  return;
}



void __cdecl DiseasePostCountryUpdate_Vampire(int param_1,int param_2)

{
  int iVar1;
  float10 fVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  float fVar11;
  float fVar12;
  
                    // 0x31f0  12  DiseasePostCountryUpdate_Vampire
  iVar1 = (*DAT_10024228)(0,100);
  if ((0.0 < *(float *)(param_1 + 0x274)) &&
     ((float)iVar1 <
      (float)(1 < *(int *)(param_1 + 0x160)) * *(float *)(param_1 + 0x54) * 60.0 + 4.0)) {
    *(float *)(param_1 + 0x280) = *(float *)(param_1 + 0x280) + 1.0;
  }
  fVar11 = *(float *)(param_1 + 0x270) / (float)param_2 + *(float *)(param_1 + 0x280);
  fVar12 = 100.0;
  if (fVar11 <= 100.0) {
    fVar12 = fVar11;
  }
  fVar2 = FUN_1001a2d0((double)fVar12);
  fVar12 = (float)param_2;
  *(float *)(param_1 + 0x468) = *(float *)(param_1 + 0x468) / 7.0 + *(float *)(param_1 + 0x490);
  *(float *)(param_1 + 0x270) = (float)fVar2;
  *(float *)(param_1 + 0x278) = *(float *)(param_1 + 0x278) / fVar12;
  *(float *)(param_1 + 0x27c) = *(float *)(param_1 + 0x27c) / fVar12;
  fVar11 = *(float *)(param_1 + 0x328) / fVar12 + *(float *)(param_1 + 0x368);
  fVar12 = 100.0;
  if (fVar11 <= 100.0) {
    fVar12 = fVar11;
  }
  auVar3._0_8_ = (double)fVar12;
  auVar3._8_8_ = 0;
  fVar2 = FUN_1001a2d0(auVar3._0_8_);
  *(float *)(param_1 + 0x328) = (float)fVar2;
  FUN_10019d60();
  auVar4._4_12_ = auVar3._4_12_;
  auVar4._0_4_ = (float)auVar3._0_8_;
  auVar3 = auVar4;
  FUN_10019d60();
  auVar5._4_12_ = auVar3._4_12_;
  auVar5._0_4_ = (float)auVar3._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x54) = auVar5._0_4_;
  FUN_10019d60();
  auVar6._4_12_ = auVar5._4_12_;
  auVar6._0_4_ = (float)auVar5._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x28c) = auVar6._0_4_;
  FUN_10019d60();
  auVar7._4_12_ = auVar6._4_12_;
  auVar7._0_4_ = (float)auVar6._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x298) = auVar7._0_4_;
  FUN_10019d60();
  auVar8._4_12_ = auVar7._4_12_;
  auVar8._0_4_ = (float)auVar7._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x290) = auVar8._0_4_;
  FUN_10019d60();
  auVar9._4_12_ = auVar8._4_12_;
  auVar9._0_4_ = (float)auVar8._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x294) = auVar9._0_4_;
  FUN_10019d60();
  auVar10._4_12_ = auVar9._4_12_;
  auVar10._0_4_ = (float)auVar9._0_8_ / auVar4._0_4_;
  *(float *)(param_1 + 0x58) = auVar10._0_4_;
  if (*(int *)(param_1 + 0x2b8) == 9) {
    FUN_10019d60();
    fVar12 = (float)auVar10._0_8_;
    *(float *)(param_1 + 0x2ec) = *(float *)(param_1 + 0x2dc) / fVar12;
    *(float *)(param_1 + 0x2e8) = *(float *)(param_1 + 0x2d8) / fVar12;
    *(float *)(param_1 + 0x2f0) = *(float *)(param_1 + 0x2e0) / fVar12;
  }
  if (0.0 < *(float *)(param_1 + 0x28)) {
    *(float *)(param_1 + 0x44) = *(float *)(param_1 + 0x3c) / *(float *)(param_1 + 0x28);
    return;
  }
  *(undefined4 *)(param_1 + 0x44) = 0;
  return;
}



void __cdecl DiseasePostLocalUpdate_Vampire(int param_1)

{
  int iVar1;
  void *extraout_ECX;
  float10 fVar2;
  float10 fVar3;
  float fVar4;
  float fVar5;
  double dVar6;
  double dVar7;
  undefined1 auVar9 [16];
  float fVar10;
  undefined1 auVar8 [16];
  
                    // 0x34b0  14  DiseasePostLocalUpdate_Vampire
  fVar10 = 0.0;
  if (0.0 <= *(float *)(param_1 + 0x40)) {
    fVar10 = *(float *)(param_1 + 0x40);
  }
  fVar5 = *(float *)(param_1 + 0x3c);
  fVar4 = *(float *)(param_1 + 0x30) * *(float *)(param_1 + 0x2c) + *(float *)(param_1 + 0x38);
  *(float *)(param_1 + 0x40) = fVar10;
  *(float *)(param_1 + 0x28) = fVar4;
  if (fVar4 < fVar5) {
    *(float *)(param_1 + 0x3c) = fVar10 * 0.01 + fVar5;
    fVar4 = *(float *)(param_1 + 0x34) * fVar10 * 0.01;
  }
  else {
    fVar4 = *(float *)(param_1 + 0x34) * fVar10;
    *(float *)(param_1 + 0x3c) = fVar5 + fVar10;
  }
  fVar10 = *(float *)(param_1 + 0x5c);
  *(float *)(param_1 + 0x38) = fVar4 + *(float *)(param_1 + 0x38);
  fVar5 = (float)(2000 - *(int *)(param_1 + 100));
  if (fVar10 < fVar5) {
    dVar6 = (double)*(float *)(param_1 + 0x18) / 50.0 + 1.0;
    dVar7 = dVar6;
    FUN_10019d60();
    fVar5 = (float)(dVar6 * dVar7 * 2e-08);
    fVar4 = *(float *)(param_1 + 0x60) + fVar5;
    *(float *)(param_1 + 0x60) = fVar4;
    if (fVar4 < 0.0) {
      *(undefined4 *)(param_1 + 0x60) = 0;
    }
    fVar5 = fVar10 + fVar5;
    *(float *)(param_1 + 0x5c) = fVar5;
  }
  auVar8 = ZEXT416((uint)fVar5);
  FUN_10018970(*(uint *)(param_1 + 0x248),*(int *)(param_1 + 0x24c),100,0);
  FUN_10019d60();
  auVar9._4_12_ = auVar8._4_12_;
  auVar9._0_4_ = (float)auVar8._0_8_;
  auVar8 = auVar9;
  FUN_10019d60();
  fVar10 = auVar9._0_4_ / (float)auVar8._0_8_;
  dVar7 = (double)fVar10;
  if (0.0 <= fVar10) {
    fVar2 = FUN_1001a2d0(dVar7 + 0.5);
  }
  else {
    fVar2 = FUN_10015ac0(dVar7 - 0.5);
  }
  auVar8 = ZEXT416((uint)*(float *)(param_1 + 0x58));
  if (0.0 < *(float *)(param_1 + 0x58)) {
    iVar1 = (*DAT_10024228)(0,100);
    FUN_10019d60();
    dVar7 = (double)(float)auVar8._0_8_;
    FUN_1001a040(extraout_ECX);
    fVar3 = (float10)(*DAT_1002422c)(0,((float)dVar7 + 2.0) * 0.5);
    if (iVar1 < 0x1e) {
      dVar7 = (double)(float)fVar3;
      if (0.0 <= (float)fVar3) {
        fVar3 = FUN_1001a2d0(dVar7 + 0.5);
      }
      else {
        fVar3 = FUN_10015ac0(dVar7 - 0.5);
      }
      fVar10 = 0.0;
      if (0.0 <= (float)fVar3) {
        fVar10 = (float)fVar3;
      }
    }
    else {
      fVar10 = 0.0;
    }
    fVar5 = *(float *)(param_1 + 0x60);
    if (fVar5 <= fVar10) {
      *(undefined4 *)(param_1 + 0x60) = 0;
    }
    else {
      *(float *)(param_1 + 0x60) = fVar5 - fVar10;
      fVar5 = fVar10;
    }
    *(int *)(param_1 + 4) = *(int *)(param_1 + 4) + (int)(fVar5 + (float)fVar2);
    *(int *)(param_1 + 0x1c4) = *(int *)(param_1 + 0x1c4) + (int)(fVar5 + (float)fVar2);
  }
  if (*(int *)(param_1 + 0xe4) == 0) {
    if ((*(float *)(param_1 + 0x28) <= *(float *)(param_1 + 0x3c)) ||
       (*(int *)(param_1 + 0xe8) != 0)) {
      *(undefined4 *)(param_1 + 0xe4) = 1;
      return;
    }
  }
  else if ((*(float *)(param_1 + 0x3c) <= *(float *)(param_1 + 0x28) &&
            *(float *)(param_1 + 0x28) != *(float *)(param_1 + 0x3c)) &&
          (*(int *)(param_1 + 0xe8) == 0)) {
    *(undefined4 *)(param_1 + 0xe4) = 0;
  }
  return;
}



void __cdecl LocalDiseaseTest(int param_1)

{
  undefined4 *******pppppppuVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  
                    // 0x37e0  27  LocalDiseaseTest
  if (DAT_10024230 != (code *)0x0) {
    (*DAT_10024230)("LOCAL DISEASE TEST");
  }
  *(float *)(param_1 + 0xd0) = *(float *)(param_1 + 0xd0) + 0.111;
  *(int *)(param_1 + 0x100) = *(int *)(param_1 + 0x100) * 2;
  *(float *)(param_1 + 0xb8) = *(float *)(param_1 + 0xb8) - 0.03;
  *(float *)(param_1 + 0x68) = *(float *)(param_1 + 0x68) * 3.0;
  uVar4 = FUN_10019960(*(uint *)(param_1 + 0x30),*(uint *)(param_1 + 0x34),2,0);
  *(int *)(param_1 + 0x1f0) = *(int *)(param_1 + 0x1f0) + 0x17;
  *(undefined8 *)(param_1 + 0x30) = uVar4;
  *(undefined4 *)(param_1 + 0x200) = 1;
  *(float *)(param_1 + 0x170) = *(float *)(param_1 + 0x170) + 1.86;
  *(float *)(param_1 + 0x184) = *(float *)(param_1 + 0x184) + 1.0;
  *(float *)(param_1 + 0x1d4) = *(float *)(param_1 + 0x1d4) + 34.5;
  iVar3 = 10;
  do {
    iVar2 = iVar3;
    (*DAT_1002422c)(0,0x42c80000);
    pppppppuVar1 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar1,0x10020640);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)();
    }
    iVar3 = iVar2 + -1;
  } while (iVar3 != 0);
  iVar2 = iVar2 + 9;
  do {
    (*DAT_10024228)(0,100);
    pppppppuVar1 = (undefined4 *******)FUN_1000ae82(0x100);
    FUN_10002d60(pppppppuVar1,0x1002064c);
    if (DAT_10024230 != (code *)0x0) {
      (*DAT_10024230)();
    }
    iVar2 = iVar2 + -1;
  } while (iVar2 != 0);
  return;
}



void __cdecl LocalDiseaseUpdate(int param_1,int param_2,int param_3)

{
  float fVar1;
  uint uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  float10 fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  double dVar10;
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  float fVar20;
  float local_4c;
  float local_48;
  undefined1 auVar11 [16];
  
                    // 0x3970  28  LocalDiseaseUpdate
  auVar11._0_12_ = ZEXT812(0x3f800000);
  auVar11._12_4_ = 0;
  local_4c = 1.0;
  if (*(int *)(param_2 + 0x90) == 0) {
    *(undefined4 *)(param_1 + 0xbc) = 0x3d4ccccd;
  }
  else {
    *(undefined4 *)(param_1 + 0xbc) = 0x3f800000;
  }
  if (*(int *)(param_3 + 8) != 0) {
    fVar7 = *(float *)(param_1 + 0xbc) * 3.0;
    auVar11 = ZEXT416((uint)fVar7);
    *(float *)(param_1 + 0xbc) = fVar7;
  }
  uVar2 = *(uint *)(param_1 + 0x20);
  uVar3 = *(uint *)(param_1 + 0x10);
  iVar4 = *(int *)(param_1 + 0x24) + *(int *)(param_1 + 0x14) +
          (uint)CARRY4(uVar2,*(uint *)(param_1 + 0x10));
  FUN_10019d60();
  dVar10 = auVar11._0_8_;
  FUN_10019d60();
  fVar7 = (float)(dVar10 / auVar11._0_8_);
  auVar11 = ZEXT416((uint)fVar7);
  *(float *)(param_1 + 0x70) = fVar7;
  FUN_10019d60();
  dVar10 = auVar11._0_8_;
  FUN_10019d60();
  fVar7 = (float)(dVar10 / auVar11._0_8_);
  auVar11 = ZEXT416((uint)fVar7);
  *(float *)(param_1 + 0x74) = fVar7;
  FUN_10019d60();
  dVar10 = auVar11._0_8_;
  FUN_10019d60();
  fVar7 = (float)(dVar10 / auVar11._0_8_);
  auVar11 = ZEXT416((uint)fVar7);
  *(float *)(param_1 + 0x78) = fVar7;
  FUN_10019d60();
  auVar12._4_12_ = auVar11._4_12_;
  auVar12._0_4_ = (float)auVar11._0_8_;
  auVar11 = auVar12;
  FUN_10019d60();
  auVar13._4_12_ = auVar11._4_12_;
  auVar13._0_4_ = (float)auVar11._0_8_;
  *(float *)(param_1 + 0x120) = auVar12._0_4_ / auVar13._0_4_;
  FUN_10019d60();
  auVar14._4_12_ = auVar13._4_12_;
  auVar14._0_4_ = (float)auVar13._0_8_;
  auVar11 = auVar14;
  FUN_10019d60();
  auVar15._4_12_ = auVar11._4_12_;
  auVar15._0_4_ = (float)auVar11._0_8_;
  *(float *)(param_1 + 0x124) = auVar14._0_4_ / auVar15._0_4_;
  FUN_10019d60();
  auVar16._4_12_ = auVar15._4_12_;
  auVar16._0_4_ = (float)auVar15._0_8_;
  local_48 = 0.0;
  if (0.5 <= auVar16._0_4_) {
    auVar11 = auVar16;
    FUN_10019d60();
    auVar17._4_12_ = auVar11._4_12_;
    auVar17._0_4_ = (float)auVar11._0_8_ / auVar16._0_4_;
    *(float *)(param_1 + 0x13c) = auVar17._0_4_;
    FUN_10019d60();
    auVar18._4_12_ = auVar17._4_12_;
    auVar18._0_4_ = (float)auVar17._0_8_ / auVar16._0_4_;
    *(float *)(param_1 + 0x140) = auVar18._0_4_;
    FUN_10019d60();
    *(float *)(param_1 + 0x144) = (float)auVar18._0_8_ / auVar16._0_4_;
  }
  else {
    *(undefined4 *)(param_1 + 0x140) = 0;
    *(undefined4 *)(param_1 + 0x13c) = 0;
    *(undefined4 *)(param_1 + 0x144) = 0x3f800000;
  }
  fVar7 = 1.0;
  iVar5 = 0;
  *(undefined4 *)(param_1 + 0xa0) = 0;
  fVar20 = 0.0;
  *(undefined4 *)(param_1 + 0x9c) = 0;
  *(undefined4 *)(param_1 + 0x98) = 0;
  *(undefined4 *)(param_1 + 0x94) = 0;
  *(undefined4 *)(param_1 + 0x90) = 0;
  *(undefined4 *)(param_1 + 0x8c) = 0;
  *(undefined4 *)(param_1 + 0x88) = 0;
  *(undefined4 *)(param_1 + 0x130) = 0;
  *(undefined4 *)(param_1 + 0x134) = 0;
  *(undefined4 *)(param_1 + 300) = 0;
  if (*(int *)(param_3 + 0x2b8) == 9) {
    if (*(int *)(param_2 + 0x44) != 0) {
      iVar5 = 6;
      fVar7 = 0.9;
      fVar20 = *(float *)(param_3 + 0xf0) * 6.0 + 0.0;
    }
    if (*(int *)(param_2 + 0x48) != 0) {
      iVar5 = iVar5 + 3;
      fVar20 = fVar20 + *(float *)(param_3 + 0xf4) * 3.0;
      fVar7 = fVar7 * 1.1;
    }
    if (*(int *)(param_2 + 0x4c) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0xf8) * 2.0;
      fVar7 = fVar7 * 0.8;
    }
    if (*(int *)(param_2 + 0x50) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0xfc) * 2.0;
      fVar7 = fVar7 * 1.2;
    }
    if (*(int *)(param_2 + 0x54) != 0) {
      iVar5 = iVar5 + 8;
      fVar20 = fVar20 + *(float *)(param_3 + 0x100) * 8.0;
      fVar7 = fVar7 * 0.9;
    }
    if (*(int *)(param_2 + 0x58) != 0) {
      iVar5 = iVar5 + 10;
      fVar20 = fVar20 + *(float *)(param_3 + 0x104) * 10.0;
      fVar7 = fVar7 * 0.9;
    }
    if (*(int *)(param_2 + 0x5c) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0x108) * 2.0;
      fVar7 = fVar7 * 1.1;
    }
    if (*(int *)(param_2 + 0x60) == 0) goto LAB_10003e77;
    fVar20 = fVar20 + *(float *)(param_3 + 0x10c) * 2.0;
    fVar7 = fVar7 * 0.75;
  }
  else {
    if (*(int *)(param_2 + 0x44) != 0) {
      iVar5 = 0x1e;
      fVar20 = *(float *)(param_3 + 0xf0) * 30.0 + 0.0;
    }
    if (*(int *)(param_2 + 0x48) != 0) {
      iVar5 = iVar5 + 3;
      fVar20 = fVar20 + *(float *)(param_3 + 0xf4) * 3.0;
    }
    if (*(int *)(param_2 + 0x4c) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0xf8) * 2.0;
    }
    if (*(int *)(param_2 + 0x50) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0xfc) * 2.0;
    }
    if (*(int *)(param_2 + 0x54) != 0) {
      iVar5 = iVar5 + 10;
      fVar20 = fVar20 + *(float *)(param_3 + 0x100) * 10.0;
    }
    if (*(int *)(param_2 + 0x58) != 0) {
      iVar5 = iVar5 + 10;
      fVar20 = fVar20 + *(float *)(param_3 + 0x104) * 10.0;
    }
    if (*(int *)(param_2 + 0x5c) != 0) {
      iVar5 = iVar5 + 2;
      fVar20 = fVar20 + *(float *)(param_3 + 0x108) * 2.0;
    }
    if (*(int *)(param_2 + 0x60) == 0) goto LAB_10003e77;
    fVar20 = fVar20 + *(float *)(param_3 + 0x10c) * 2.0;
  }
  iVar5 = iVar5 + 2;
LAB_10003e77:
  if (fVar7 < 0.2) {
    fVar7 = 0.2;
  }
  *(float *)(param_1 + 0x170) = fVar7;
  if (iVar5 != 0) {
    local_4c = fVar20 / (float)iVar5;
  }
  fVar7 = *(float *)(param_2 + 0x7c) + *(float *)(param_3 + 0x10);
  *(float *)(param_1 + 0x5c) = fVar7;
  if (*(int *)(param_1 + 200) != 0) {
    fVar20 = *(float *)(param_3 + 0x138);
    if (*(int *)(param_3 + 0xc) != 0) {
      fVar20 = fVar20 + *(float *)(param_3 + 0x13c);
    }
    fVar8 = 0.0;
    if (0.0 <= fVar20) {
      fVar8 = fVar20;
    }
    *(float *)(param_1 + 0x5c) = (fVar8 - fVar8 * *(float *)(param_1 + 0x74)) + fVar7;
  }
  fVar7 = *(float *)(param_1 + 0x5c) * local_4c;
  *(float *)(param_1 + 0x5c) = fVar7;
  if (fVar7 < 0.05) {
    *(undefined4 *)(param_1 + 0x5c) = 0x3d4ccccd;
  }
  fVar7 = *(float *)(param_3 + 0x18) + *(float *)(param_2 + 0x88);
  *(float *)(param_1 + 0x60) = fVar7;
  if ((*(int *)(param_3 + 0x2b8) == 8) &&
     ((*(int *)(param_3 + 0x168) != 0 || (*(int *)(param_3 + 0x16c) != 0)))) {
    if (*(int *)(param_2 + 0x58) != 0) {
      *(float *)(param_1 + 0x60) = fVar7 - fVar7 * 0.2;
    }
    if (*(int *)(param_2 + 0x60) != 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) - *(float *)(param_1 + 0x60) * 0.05;
    }
    if (*(int *)(param_2 + 0x48) != 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) * 0.05 + *(float *)(param_1 + 0x60);
    }
    if (*(int *)(param_2 + 0x44) != 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) - *(float *)(param_1 + 0x60) * 0.05;
    }
    if (*(int *)(param_2 + 0x4c) != 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) * 0.05 + *(float *)(param_1 + 0x60);
    }
    if (*(int *)(param_2 + 0x50) != 0) {
      *(float *)(param_1 + 0x60) = *(float *)(param_1 + 0x60) - *(float *)(param_1 + 0x60) * 0.05;
    }
  }
  *(float *)(param_1 + 100) = *(float *)(param_2 + 0x84) + *(float *)(param_3 + 0x20);
  fVar7 = *(float *)(param_3 + 0x11c) + *(float *)(param_2 + 0x80);
  auVar11 = ZEXT416((uint)fVar7);
  *(float *)(param_1 + 0x68) = fVar7;
  FUN_10019d60();
  auVar19._4_12_ = auVar11._4_12_;
  auVar19._0_4_ = (float)auVar11._0_8_;
  auVar11 = auVar19;
  FUN_10019d60();
  *(float *)(param_1 + 0x6c) = auVar19._0_4_ / (float)auVar11._0_8_;
  if ((*(int *)(param_3 + 0x2b8) == 7) || (*(int *)(param_3 + 0x2b8) == 8)) {
    if (*(float *)(param_1 + 0x60) <= 0.05 && *(float *)(param_1 + 0x60) != 0.05) {
      *(undefined4 *)(param_1 + 0x60) = 0x3d4ccccd;
    }
  }
  else if (*(float *)(param_1 + 0x60) <= 0.0 && *(float *)(param_1 + 0x60) != 0.0) {
    *(undefined4 *)(param_1 + 0x60) = 0;
  }
  fVar7 = 0.0;
  if (*(float *)(param_1 + 100) <= 0.0 && *(float *)(param_1 + 100) != 0.0) {
    *(undefined4 *)(param_1 + 100) = 0;
  }
  iVar5 = *(int *)(param_3 + 0x2b8);
  fVar20 = *(float *)(param_1 + 0x60) - *(float *)(param_2 + 0x88) * local_4c;
  if (iVar5 == 8) {
    fVar20 = 0.5;
    if (0.5 <= *(float *)(param_3 + 0x18)) {
      fVar20 = *(float *)(param_3 + 0x18);
    }
  }
  if ((-1 < iVar4) && ((0 < iVar4 || (10 < uVar2 + uVar3)))) {
    fVar7 = (fVar20 * fVar20) / 100000.0;
  }
  if (iVar5 == 8) {
    fVar8 = fVar20 * 0.5 + 16.0;
  }
  else {
    fVar8 = fVar20;
    if (iVar5 == 7) {
      fVar8 = fVar20 * 0.9;
    }
    fVar8 = fVar8 + 30.0;
  }
  fVar9 = *(float *)(param_1 + 0x74) * *(float *)(param_1 + 0x74);
  if (iVar5 == 8) {
    fVar9 = fVar9 * 1.7;
  }
  else {
    fVar9 = fVar9 * 1.5;
  }
  fVar1 = *(float *)(param_1 + 0x70);
  if (iVar5 == 8) {
    local_48 = (*(float *)(param_1 + 0x78) * 5.0) / (*(float *)(param_1 + 0x78) + 0.2);
  }
  if ((*(byte *)(param_3 + 0x2cc) & 2) == 0) {
    iVar4 = 0x60;
    if (iVar5 == 4) {
      iVar4 = 0x56;
    }
    fVar6 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f800000);
    fVar20 = ((float)fVar6 * ((fVar1 * 3.0) / (fVar1 + 0.3)) +
             local_48 + fVar9 * (fVar20 / fVar8) * (fVar20 / fVar8) + fVar7) *
             *(float *)(param_2 + 0x34) * ((float)iVar4 + *(float *)(param_3 + 0x164)) +
             *(float *)(param_1 + 0x4c);
    fVar7 = 100.0;
    if (fVar20 <= 100.0) {
      fVar7 = fVar20;
    }
    fVar6 = FUN_1001a2d0((double)fVar7);
    *(float *)(param_1 + 0x48) = (float)fVar6;
    return;
  }
  *(undefined4 *)(param_1 + 0x48) = 0;
  return;
}



void __cdecl LocalDiseaseUpdateSecond(int param_1,int param_2,int param_3)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  float10 fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  double dVar9;
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  float fVar13;
  float fVar14;
  double dVar15;
  float local_54;
  float local_4c;
  undefined1 auVar10 [16];
  
                    // 0x4260  30  LocalDiseaseUpdateSecond
  uVar1 = *(uint *)(param_1 + 0x20) + *(uint *)(param_1 + 0x10);
  iVar2 = *(int *)(param_1 + 0x24) + *(int *)(param_1 + 0x14) +
          (uint)CARRY4(*(uint *)(param_1 + 0x20),*(uint *)(param_1 + 0x10));
  if (*(int *)(param_3 + 0x2b8) == 5) {
    *(undefined4 *)(param_1 + 0x54) = 0x3f800000;
  }
  fVar6 = *(float *)(param_1 + 0x54) * *(float *)(param_2 + 0x38) * *(float *)(param_2 + 0x30);
  auVar10 = ZEXT416((uint)fVar6);
  if (*(int *)(param_3 + 0x2b8) == 9) {
    FUN_10019960(*(uint *)(param_1 + 0x110),*(uint *)(param_1 + 0x114),*(uint *)(param_3 + 0x3a8),
                 *(uint *)(param_3 + 0x3ac));
    if (*(int *)(param_3 + 0x160) < 2) {
      FUN_10019d60();
      dVar9 = auVar10._0_8_;
      dVar15 = 2.0;
    }
    else {
      FUN_10019d60();
      dVar9 = (double)((float)auVar10._0_8_ * (*(float *)(param_3 + 0x164) + 65.0) + 1.0);
      dVar15 = 4.0;
    }
    if (dVar9 <= dVar15) {
      dVar15 = dVar9;
    }
    fVar6 = (float)(dVar15 * (double)fVar6);
  }
  *(float *)(param_1 + 0x50) = fVar6;
  if (*(float *)(param_1 + 0x48) <= 0.0) {
    *(undefined4 *)(param_1 + 0x58) = 0;
  }
  else {
    *(float *)(param_1 + 0x58) = *(float *)(param_1 + 0x58) + 1.0;
  }
  fVar6 = *(float *)(param_1 + 0x5c) / 100.0;
  auVar10 = ZEXT416((uint)fVar6);
  FUN_10019d60();
  auVar11._4_12_ = auVar10._4_12_;
  auVar11._0_4_ = (float)auVar10._0_8_;
  auVar10 = auVar11;
  FUN_10019d60();
  auVar12._4_12_ = auVar10._4_12_;
  auVar12._0_4_ = ((float)auVar10._0_8_ * *(float *)(param_2 + 0x3c)) / auVar11._0_4_;
  local_54 = auVar12._0_4_;
  if (*(int *)(param_3 + 0x2b8) == 9) {
    dVar15 = (double)auVar12._0_4_;
    if (dVar15 <= 0.1) {
      dVar15 = 0.1;
    }
    auVar10._0_8_ = dVar15;
    auVar12._4_12_ = auVar10._4_12_;
    auVar12._0_4_ = (float)dVar15;
    local_54 = auVar12._0_4_;
  }
  FUN_10019d60();
  fVar7 = ((float)auVar12._0_8_ * *(float *)(param_1 + 0x68)) / auVar11._0_4_;
  fVar13 = 0.0;
  if (0.0 <= fVar7) {
    fVar13 = fVar7;
  }
  fVar8 = local_54 * fVar6;
  fVar7 = *(float *)(param_1 + 100);
  fVar7 = (fVar7 * fVar7 * fVar7) / 500000.0;
  auVar10 = ZEXT416((uint)fVar7);
  if (*(int *)(param_3 + 0xe4) == 0) {
    *(undefined4 *)(param_1 + 0xb8) = 0;
    if (*(int *)(param_3 + 0x2b8) == 8) {
      fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      dVar15 = auVar10._0_8_;
      fVar14 = 1.1;
LAB_10004619:
      fVar14 = fVar14 - *(float *)(param_1 + 0x74);
    }
    else {
      if (*(int *)(param_3 + 0x2b8) != 9) {
        fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
        FUN_10019d60();
        dVar15 = auVar10._0_8_;
        fVar14 = 1.2;
        goto LAB_10004619;
      }
      fVar4 = (float10)(*DAT_1002422c)(0,0x3f4ccccd);
      FUN_10019d60();
      dVar15 = auVar10._0_8_;
      fVar14 = 1.1 - (*(float *)(param_1 + 0x120) + *(float *)(param_1 + 0x74));
    }
    local_4c = (float)fVar4;
    local_54 = (float)dVar15;
    *(float *)(param_1 + 0x88) =
         fVar14 * local_54 * (fVar13 * fVar6 + fVar8) * local_4c + *(float *)(param_1 + 0x88);
  }
  else {
    if ((*(int *)(param_1 + 0x1c) < 0) ||
       ((*(int *)(param_1 + 0x1c) < 1 && (*(int *)(param_1 + 0x18) == 0)))) {
      iVar3 = (*DAT_10024228)(0,6);
      fVar6 = (float)iVar3 + *(float *)(param_1 + 0xb8);
    }
    else {
      fVar4 = (float10)(*DAT_1002422c)(0,0x3f4ccccd);
      fVar6 = *(float *)(param_1 + 0xb8) + (float)fVar4;
    }
    auVar10 = ZEXT416((uint)fVar6);
    *(float *)(param_1 + 0xb8) = fVar6;
    fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
    FUN_10019d60();
    local_54 = (float)auVar10._0_8_;
    fVar6 = *(float *)(param_1 + 0xb8);
    *(float *)(param_1 + 0x88) =
         *(float *)(param_1 + 0x88) -
         (((fVar6 * fVar6) / 10000.0) * local_54 * *(float *)(param_2 + 0x34) + fVar6 * (float)fVar4
         );
  }
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar5 = FUN_1001a2d0((double)local_54);
  *(float *)(param_1 + 0x8c) = (float)fVar5 * (float)(fVar4 * (float10)fVar7);
  fVar4 = (float10)(*DAT_1002422c)(0);
  if ((0.0 < *(float *)(param_3 + 0x20)) &&
     (((0 < iVar2 || (((-1 < iVar2 && (uVar1 != 0)) || (*(int *)(param_3 + 0x2b8) == 8)))) &&
      (*(int *)(param_3 + 0x16c) == 0)))) {
    *(float *)(param_1 + 0x8c) =
         *(float *)(param_1 + 0x84) * (float)fVar4 + *(float *)(param_1 + 0x8c);
  }
  fVar6 = *(float *)(param_1 + 0x8c) / 1000.0 - *(float *)(param_1 + 0x84);
  if (*(float *)(param_1 + 0x84) < fVar6) {
    *(float *)(param_1 + 0x84) = fVar6;
  }
  iVar3 = iVar2 + (uint)(0xfffffffd < uVar1);
  if (((iVar3 <= *(int *)(param_2 + 0x2c)) &&
      ((iVar3 < *(int *)(param_2 + 0x2c) || (uVar1 + 2 < *(uint *)(param_2 + 0x28))))) &&
     ((*(float *)(param_1 + 0x84) < 1.0 && (0.0 < *(float *)(param_3 + 0x20))))) {
    if (((iVar2 < 1) && ((iVar2 < 0 || (uVar1 == 0)))) && (*(int *)(param_3 + 0x2b8) != 8))
    goto LAB_100047b0;
    *(float *)(param_1 + 0x84) = *(float *)(param_1 + 0x84) + 2.0;
  }
  if (*(int *)(param_3 + 0x2b8) == 8) {
    LocalZombieUpdate(param_1,param_2,param_3);
  }
LAB_100047b0:
  if (*(int *)(param_3 + 0x2b8) == 9) {
    LocalSimianUpdate(param_1,param_2,param_3);
  }
  return;
}



void __cdecl LocalZombieUpdate(int param_1,int param_2,int param_3)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  float10 fVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  double dVar11;
  undefined4 uVar16;
  double dVar12;
  undefined1 auVar13 [12];
  undefined1 in_XMM0 [16];
  undefined1 auVar14 [16];
  float fVar17;
  float fVar18;
  float local_30;
  undefined1 auVar15 [16];
  
                    // 0x47d0  36  LocalZombieUpdate
  if (*(int *)(param_3 + 0x168) != 0) {
    if (*(int *)(param_3 + 0x174) < 6) {
      if (*(int *)(param_1 + 200) != 0) {
        iVar1 = (*DAT_10024228)(1,5);
        FUN_10019d60();
        dVar11 = in_XMM0._0_8_;
        in_XMM0 = ZEXT416((uint)(float)iVar1);
        *(float *)(param_1 + 0x90) = (float)dVar11 * *(float *)(param_3 + 0x18c) + (float)iVar1;
      }
      if (*(int *)(param_3 + 0x174) < 6) goto LAB_10004a47;
    }
    FUN_10019d60();
    auVar14._4_12_ = in_XMM0._4_12_;
    auVar14._0_4_ = (float)in_XMM0._0_8_ * *(float *)(param_3 + 0x18c);
    *(float *)(param_1 + 0x90) = auVar14._0_4_;
    if (*(int *)(param_1 + 200) != 0) {
      iVar1 = (*DAT_10024228)(1,5);
      fVar5 = (float)iVar1 + *(float *)(param_1 + 0x90);
      auVar14 = ZEXT416((uint)fVar5);
      *(float *)(param_1 + 0x90) = fVar5;
    }
    fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
    fVar17 = (1.0 - (float)fVar4) * *(float *)(param_3 + 0x194) + (float)fVar4;
    fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
    FUN_10019d60();
    fVar5 = *(float *)(param_2 + 0xa0);
    fVar7 = *(float *)(param_1 + 0x78);
    fVar6 = *(float *)(param_1 + 0x60) / 100.0;
    auVar15 = ZEXT416((uint)fVar6);
    FUN_10019d60();
    fVar7 = (1.03 - (fVar5 + fVar7)) * fVar6 * (float)auVar15._0_8_ * (float)fVar4 *
            *(float *)(param_2 + 0x3c);
    auVar15 = ZEXT416((uint)fVar7);
    fVar5 = (float)auVar14._0_8_;
    if (fVar7 <= (float)auVar14._0_8_) {
      fVar5 = fVar7;
    }
    *(float *)(param_1 + 0x98) = fVar5 * fVar17;
    fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
    FUN_10019d60();
    fVar5 = *(float *)(param_2 + 0xa0);
    fVar7 = *(float *)(param_1 + 0x78);
    fVar6 = *(float *)(param_1 + 0x60) / 100.0;
    auVar14 = ZEXT416((uint)fVar6);
    FUN_10019d60();
    fVar7 = (1.05 - (fVar5 + fVar7)) * fVar6 * (float)auVar14._0_8_ * (float)fVar4 *
            *(float *)(param_2 + 0x3c);
    fVar5 = (float)auVar15._0_8_;
    if (fVar7 <= (float)auVar15._0_8_) {
      fVar5 = fVar7;
    }
    *(float *)(param_1 + 0x94) = fVar5 * fVar17;
  }
LAB_10004a47:
  if (*(int *)(param_3 + 0x16c) == 0) goto LAB_10005181;
  *(int *)(param_1 + 0xcc) = *(int *)(param_1 + 0xcc) + 1;
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar6 = 1.0 - (float)fVar4;
  fVar7 = *(float *)(param_3 + 0x194) * fVar6;
  fVar6 = fVar6 - fVar7;
  fVar7 = fVar7 + (float)fVar4;
  fVar5 = 1.0;
  if (fVar7 <= 1.0) {
    fVar5 = fVar7;
  }
  fVar7 = 0.0;
  if (0.0 <= fVar6) {
    fVar7 = fVar6;
  }
  uVar16 = 0;
  fVar17 = fVar7;
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  FUN_10019d60();
  fVar8 = 1.03 - (*(float *)(param_2 + 0xa0) + *(float *)(param_1 + 0x78));
  auVar14 = ZEXT416((uint)fVar8);
  fVar6 = *(float *)(param_1 + 0x60);
  FUN_10019d60();
  dVar12 = (double)(fVar8 * (fVar6 / 100.0) * (float)auVar14._0_8_ * (float)fVar4 *
                   *(float *)(param_2 + 0x3c));
  dVar11 = (double)CONCAT44(uVar16,fVar17);
  if (dVar12 <= (double)CONCAT44(uVar16,fVar17)) {
    dVar11 = dVar12;
  }
  fVar8 = (float)((double)fVar5 * dVar11);
  fVar9 = (float)((double)fVar7 * dVar11);
  auVar14 = ZEXT416((uint)fVar9);
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  FUN_10019d60();
  fVar6 = *(float *)(param_2 + 0xa0);
  fVar17 = *(float *)(param_1 + 0x78);
  fVar10 = *(float *)(param_1 + 0x60) / 100.0;
  auVar15 = ZEXT416((uint)fVar10);
  FUN_10019d60();
  fVar17 = (1.05 - (fVar6 + fVar17)) * fVar10 * (float)auVar15._0_8_ * (float)fVar4 *
           *(float *)(param_2 + 0x3c);
  fVar6 = (float)auVar14._0_8_;
  if (fVar17 <= (float)auVar14._0_8_) {
    fVar6 = fVar17;
  }
  fVar5 = fVar6 * fVar5;
  fVar10 = (*(float *)(param_3 + 0x19c) + *(float *)(param_2 + 100)) -
           (*(float *)(param_3 + 0x198) + *(float *)(param_1 + 0xd0));
  fVar17 = 0.0;
  if (0.0 <= fVar10) {
    fVar17 = fVar10;
  }
  auVar14 = ZEXT416((uint)fVar17);
  fVar4 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
  FUN_10019d60();
  fVar10 = (float)auVar14._0_8_ * fVar17 * *(float *)(param_1 + 0x78) * (float)fVar4;
  if ((*(int *)(param_1 + 0x1c) < 1) &&
     ((((*(int *)(param_1 + 0x1c) < 0 || (*(uint *)(param_1 + 0x18) < 100)) &&
       (-1 < *(int *)(param_2 + 0x24))) &&
      ((0 < *(int *)(param_2 + 0x24) || (100 < *(uint *)(param_2 + 0x20))))))) {
    fVar10 = fVar10 + fVar17;
  }
  fVar17 = 0.0;
  if (0.0 <= fVar10) {
    fVar17 = fVar10;
  }
  auVar15._0_12_ = ZEXT812(0x40000000);
  auVar15._12_4_ = 0;
  local_30 = 2.0;
  if (*(int *)(param_2 + 0x54) != 0) {
    if (*(float *)(param_3 + 700) <= 0.0) {
      auVar13 = ZEXT812(0x40e00000);
    }
    else {
      auVar13 = ZEXT812(0x40200000);
    }
    auVar15._12_4_ = 0;
    auVar15._0_12_ = auVar13;
    local_30 = auVar13._0_4_;
    if ((*(int *)(param_2 + 0x54) != 0) && (*(int *)(param_3 + 0x1c0) != 0)) {
      auVar15._0_4_ = local_30 * 0.5;
      auVar15._4_8_ = auVar13._4_8_;
      auVar15._12_4_ = 0;
      local_30 = auVar15._0_4_;
    }
  }
  if (*(int *)(param_2 + 0x58) != 0) {
    auVar15._0_4_ = auVar15._0_4_ - 1.9;
    local_30 = auVar15._0_4_;
  }
  if (*(int *)(param_2 + 0x5c) != 0) {
    auVar15._0_4_ = auVar15._0_4_ + 1.5;
    local_30 = auVar15._0_4_;
  }
  if (*(int *)(param_2 + 0x60) != 0) {
    auVar15._0_4_ = auVar15._0_4_ - 1.2;
    local_30 = auVar15._0_4_;
  }
  fVar4 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
  iVar1 = *(int *)(param_1 + 0x1c);
  FUN_10019d60();
  fVar10 = *(float *)(param_1 + 0xd8);
  fVar18 = 0.01;
  if (0.01 <= local_30) {
    fVar18 = local_30;
  }
  fVar18 = (float)auVar15._0_8_ * *(float *)(param_3 + 0x1a0) *
           (*(float *)(param_1 + 0xdc) + fVar10) * fVar18 * *(float *)(param_3 + 0x1a8) *
           (float)fVar4 * *(float *)(param_3 + 0x1ac);
  if (((iVar1 < 0) || (((iVar1 < 1 && (*(int *)(param_1 + 0x18) == 0)) || (0.0 < fVar5 + fVar8))))
     || (*(int *)(param_1 + 0xcc) < 0xf)) {
    *(undefined4 *)(param_1 + 0xd8) = 0x3f800000;
  }
  else {
    *(float *)(param_1 + 0xd8) = fVar10 * 0.05 + 0.005 + fVar10;
  }
  fVar10 = 0.0;
  if (0.0 <= fVar9) {
    fVar10 = fVar9;
  }
  *(float *)(param_1 + 0x9c) = fVar10 + *(float *)(param_1 + 0x9c);
  fVar9 = 0.0;
  if (0.0 <= fVar8) {
    fVar9 = fVar8;
  }
  *(float *)(param_1 + 0x98) = fVar9 + *(float *)(param_1 + 0x98);
  fVar8 = 0.0;
  if (0.0 <= fVar6 * fVar7) {
    fVar8 = fVar6 * fVar7;
  }
  *(float *)(param_1 + 0x104) = fVar8;
  fVar7 = 0.0;
  if (0.0 <= fVar5) {
    fVar7 = fVar5;
  }
  *(float *)(param_1 + 0x94) = fVar7 + *(float *)(param_1 + 0x94);
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar5 = *(float *)(param_1 + 0xe0);
  *(float *)(param_1 + 0xa0) = (float)fVar4 * fVar5 + *(float *)(param_1 + 0xa0);
  if (fVar5 < fVar18 / 1000.0 - fVar5) {
    *(float *)(param_1 + 0xe0) = fVar18 / 1000.0 - fVar5;
  }
  uVar3 = *(uint *)(param_2 + 0xc0) + *(uint *)(param_2 + 0x20);
  iVar2 = *(int *)(param_2 + 0xc4) + *(int *)(param_2 + 0x24) +
          (uint)CARRY4(*(uint *)(param_2 + 0xc0),*(uint *)(param_2 + 0x20)) +
          (uint)(0xfffffffd < uVar3);
  iVar1 = *(int *)(param_2 + 0x2c) + *(int *)(param_2 + 0xbc) +
          (uint)CARRY4(*(uint *)(param_2 + 0x28),*(uint *)(param_2 + 0xb8));
  if (((iVar2 <= iVar1) &&
      ((iVar2 < iVar1 || (uVar3 + 2 < *(uint *)(param_2 + 0x28) + *(uint *)(param_2 + 0xb8))))) &&
     (*(float *)(param_1 + 0xe0) < 1.0)) {
    *(float *)(param_1 + 0xe0) = *(float *)(param_1 + 0xe0) + 2.0;
  }
  fVar5 = 0.0;
  if (0.0 <= fVar18 + fVar17) {
    fVar5 = fVar18 + fVar17;
  }
  fVar5 = fVar5 + *(float *)(param_1 + 0xa0);
  *(float *)(param_1 + 0xa0) = fVar5;
  if (*(int *)(param_2 + 0x78) == 1) {
    iVar1 = *(int *)(param_2 + 0xbc);
    if (iVar1 < 1) {
      if ((iVar1 < 0) || (*(uint *)(param_2 + 0xb8) < 100)) {
        fVar5 = *(float *)(param_2 + 100) / 50.0 + 0.01 + *(float *)(param_2 + 0x6c);
      }
      else {
        if ((0 < iVar1) || ((-1 < iVar1 && (9999 < *(uint *)(param_2 + 0xb8))))) goto LAB_10005002;
        fVar5 = *(float *)(param_2 + 0x6c) + 0.001;
      }
    }
    else {
LAB_10005002:
      if (fVar5 <= *(float *)(param_1 + 0x98) + *(float *)(param_1 + 0x94)) {
        fVar5 = *(float *)(param_2 + 0xa8) + *(float *)(param_2 + 0xa0);
        if (fVar5 < *(float *)(param_2 + 0xac) || fVar5 == *(float *)(param_2 + 0xac)) {
          fVar5 = *(float *)(param_2 + 0x6c) - 0.001;
        }
        else {
          fVar5 = *(float *)(param_2 + 0x6c) - 0.01;
        }
      }
      else {
        fVar5 = *(float *)(param_2 + 0x6c) + 0.002;
      }
    }
    *(float *)(param_2 + 0x6c) = fVar5;
  }
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  iVar1 = (*DAT_10024228)(0,10);
  if ((((*(float *)(param_3 + 0x54) + *(float *)(param_3 + 0x58) + *(float *)(param_3 + 0x28c) <
         (float)fVar4) && (iVar1 < 1)) && (*(int *)(param_1 + 0x1c) < 1)) &&
     ((*(int *)(param_1 + 0x1c) < 0 || (*(int *)(param_1 + 0x18) == 0)))) {
    *(float *)(param_2 + 0x6c) = *(float *)(param_2 + 0x6c) + 0.03;
  }
  if (100 < *(int *)(param_3 + 0x174)) {
    if (((0x32 < *(int *)(param_3 + 0x178)) && (*(int *)(param_3 + 4) < 0x19)) &&
       (*(float *)(param_3 + 0x58) < 0.0001)) {
      *(float *)(param_2 + 0x6c) = *(float *)(param_2 + 0x6c) + 0.1;
    }
    if (((100 < *(int *)(param_3 + 0x174)) && (*(int *)(param_1 + 0x1c) < 1)) &&
       ((((*(int *)(param_1 + 0x1c) < 0 || (*(int *)(param_1 + 0x18) == 0)) &&
         ((((*(float *)(param_3 + 0x54) < 0.001 && (*(float *)(param_3 + 0x58) < 0.001)) &&
           (*(int *)(param_3 + 4) < 0x1e)) && (-1 < *(int *)(param_2 + 0x24))))) &&
        ((0 < *(int *)(param_2 + 0x24) || (10000 < *(uint *)(param_2 + 0x20))))))) {
      *(float *)(param_2 + 0x6c) = *(float *)(param_2 + 0x6c) + 0.1;
    }
  }
  if (*(float *)(param_2 + 0x6c) <= 0.0 && *(float *)(param_2 + 0x6c) != 0.0) {
    *(undefined4 *)(param_2 + 0x6c) = 0;
  }
LAB_10005181:
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  iVar1 = *(int *)(param_2 + 0xbc);
  fVar5 = (*(float *)(param_2 + 0x68) - *(float *)(param_2 + 100)) * 10.0 * (float)fVar4 * 0.001;
  if (fVar5 <= 0.0001) {
    fVar5 = 0.0001;
  }
  fVar5 = fVar5 + *(float *)(param_2 + 100);
  *(float *)(param_2 + 100) = fVar5;
  if ((iVar1 < 1) && ((iVar1 < 0 || (*(uint *)(param_2 + 0xb8) < 100)))) {
    *(float *)(param_2 + 100) = fVar5 + 0.001;
  }
  if (*(int *)(param_2 + 0x44) != 0) {
    *(float *)(param_2 + 100) = *(float *)(param_2 + 100) + 0.001;
  }
  if (*(int *)(param_2 + 0x78) == 1) {
    *(float *)(param_2 + 100) = *(float *)(param_2 + 100) + 0.001;
  }
  iVar2 = *(int *)(param_2 + 0xc4) + *(int *)(param_2 + 0x24) +
          (uint)CARRY4(*(uint *)(param_2 + 0xc0),*(uint *)(param_2 + 0x20));
  if ((iVar2 <= iVar1) &&
     ((iVar2 < iVar1 ||
      (*(uint *)(param_2 + 0xc0) + *(uint *)(param_2 + 0x20) < *(uint *)(param_2 + 0xb8))))) {
    *(float *)(param_2 + 100) = *(float *)(param_2 + 100) - 0.003;
  }
  if (*(int *)(param_3 + 0x160) == 0) {
    fVar5 = 0.55;
  }
  else {
    fVar5 = 1.0;
  }
  fVar5 = fVar5 * *(float *)(param_2 + 0x68);
  fVar7 = *(float *)(param_2 + 100);
  if (fVar5 <= *(float *)(param_2 + 100)) {
    fVar7 = fVar5;
  }
  *(float *)(param_2 + 100) = fVar7;
  return;
}



void __cdecl LocalSimianUpdate(int param_1,int param_2,int param_3)

{
  float fVar1;
  uint uVar2;
  int iVar3;
  float10 fVar4;
  float fVar5;
  float fVar6;
  double dVar7;
  float fVar8;
  float fVar9;
  
                    // 0x5290  34  LocalSimianUpdate
  dVar7 = (double)(ulonglong)(uint)*(float *)(param_2 + 0x108);
  if ((0.0 < *(float *)(param_2 + 0x108)) &&
     (dVar7 = (double)*(float *)(param_1 + 0x70), 0.1 < dVar7)) {
    iVar3 = (*DAT_10024228)(0,800);
    fVar5 = *(float *)(param_2 + 0x108) * 100.0;
    dVar7 = (double)(ulonglong)(uint)fVar5;
    if ((float)iVar3 < (1.0 - *(float *)(param_2 + 0x30)) * fVar5) {
      fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      fVar5 = (float)dVar7 * *(float *)(param_2 + 0x108) * (float)fVar4 * 0.02 *
              *(float *)(param_2 + 0x3c) * (1.0 - *(float *)(param_2 + 0x30));
      dVar7 = (double)(ulonglong)(uint)fVar5;
      fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      uVar2 = *(uint *)(param_2 + 0x24);
      fVar9 = 1.0;
      fVar1 = (float)dVar7 * *(float *)(param_2 + 0x108) * (float)fVar4 * 0.02 *
              *(float *)(param_2 + 0x3c) *
              ((*(float *)(param_1 + 0x60) / 100.0) * (1.0 - *(float *)(param_2 + 0x30)) + 1.0);
      dVar7 = (double)(ulonglong)(uint)fVar1;
      if ((-1 < (int)uVar2) && ((0 < (int)uVar2 || (*(uint *)(param_2 + 0x20) != 0)))) {
        FUN_10019960(*(uint *)(param_2 + 200),*(uint *)(param_2 + 0xcc),*(uint *)(param_2 + 0x20),
                     uVar2);
        FUN_10019d60();
        fVar9 = (float)dVar7;
      }
      fVar8 = (1.0 - fVar9) * fVar5;
      fVar6 = 0.0;
      if (0.0 <= fVar8) {
        fVar6 = fVar8;
      }
      *(float *)(param_1 + 0x148) = fVar6 + *(float *)(param_1 + 0x148);
      fVar6 = 0.0;
      if (0.0 <= fVar9 * fVar5) {
        fVar6 = fVar9 * fVar5;
      }
      *(float *)(param_1 + 0x14c) = fVar6 + *(float *)(param_1 + 0x14c);
      fVar5 = 0.0;
      if (0.0 <= fVar1) {
        fVar5 = fVar1;
      }
      *(float *)(param_1 + 0x8c) = fVar5 + *(float *)(param_1 + 0x8c);
      fVar5 = *(float *)(param_2 + 0x108) * 0.9;
      dVar7 = (double)(ulonglong)(uint)fVar5;
      if (1.0 <= fVar5) {
        dVar7 = 5.26354424712089e-315;
      }
      if (SUB84(dVar7,0) <= 0.0) {
        dVar7 = 0.0;
      }
      *(int *)(param_2 + 0x108) = SUB84(dVar7,0);
    }
  }
  FUN_10019d60();
  *(int *)(param_1 + 0x160) = *(int *)(param_1 + 0x160) + 1;
  fVar9 = (float)dVar7;
  *(undefined4 *)(param_1 + 0x194) = 0;
  *(float *)(param_1 + 0x128) = fVar9;
  fVar5 = *(float *)(param_2 + 0x100);
  fVar1 = *(float *)(param_3 + 0x2f8);
  *(undefined4 *)(param_1 + 0x184) = 0;
  *(float *)(param_1 + 0x17c) = *(float *)(param_1 + 0x170) * fVar5 + fVar1;
  if (fVar9 < 10.0) {
    *(undefined4 *)(param_1 + 0x184) = 0x3dcccccd;
    return;
  }
  if (fVar9 < 100.0) {
    *(undefined4 *)(param_1 + 0x184) = 0x3e4ccccd;
    return;
  }
  if (fVar9 < 500.0) {
    *(undefined4 *)(param_1 + 0x184) = 0x3ecccccd;
    return;
  }
  if (fVar9 < 1000.0) {
    *(undefined4 *)(param_1 + 0x184) = 0x3f19999a;
    return;
  }
  if (fVar9 < 5000.0) {
    *(undefined4 *)(param_1 + 0x184) = 0x3f4ccccd;
    return;
  }
  *(undefined4 *)(param_1 + 0x184) = 0x3f800000;
  return;
}



void __cdecl LocalSimianUpdateSecond(int param_1,int param_2,int param_3,int param_4)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  float10 fVar5;
  float10 fVar6;
  float fVar7;
  float fVar8;
  double dVar9;
  undefined4 uVar13;
  undefined1 auVar10 [12];
  undefined1 auVar11 [16];
  float fVar14;
  double dVar15;
  double dVar16;
  longlong lVar17;
  float local_60;
  float local_54;
  undefined8 local_48;
  undefined1 auVar12 [16];
  
                    // 0x55c0  35  LocalSimianUpdateSecond
  local_60 = *(float *)(param_1 + 0x17c) / 100.0;
  if ((0.0 < *(float *)(param_3 + 0x2f8)) && (local_60 <= 0.01)) {
    local_60 = 0.01;
  }
  auVar12._0_4_ = *(float *)(param_3 + 0x304);
  *(float *)(param_1 + 0x180) = auVar12._0_4_;
  if (0.01 <= *(float *)(param_2 + 0x30)) {
    local_54 = *(float *)(param_2 + 0x30) * (*(float *)(param_2 + 0x104) / 100.0);
  }
  else {
    local_54 = 0.0;
  }
  fVar8 = 0.0;
  if (*(int *)(param_2 + 0xe4) == 1) {
    fVar5 = (float10)(*DAT_1002422c)(0x3da3d70a,0x3e0f5c29);
    fVar8 = (float)fVar5;
  }
  fVar7 = 0.0;
  if (0.0 <= local_54) {
    fVar7 = local_54;
  }
  if (*(int *)(param_2 + 0xe4) == 1) {
    local_60 = (*(float *)(param_3 + 900) + 1.3) * local_60;
  }
  if (0 < param_4) {
    *(float *)(param_1 + 0x158) =
         *(float *)(param_1 + 0x184) * 0.05 * *(float *)(param_1 + 0x140) *
         (1.0 - *(float *)(param_3 + 0x30c) * 0.5) + *(float *)(param_1 + 0x158);
    local_60 = local_60 * 1.4;
  }
  fVar5 = (float10)(*DAT_1002422c)(0,0x3f800000);
  dVar15 = 1.1 - (double)*(float *)(param_1 + 0x140);
  dVar9 = (double)((float)fVar5 * local_60);
  dVar16 = 0.1;
  if (0.1 <= dVar15) {
    dVar16 = dVar15;
  }
  dVar16 = dVar16 * dVar9;
  FUN_10019d60();
  fVar14 = (float)(dVar16 * (double)(float)dVar9 * (double)(2.0 - *(float *)(param_2 + 0x30)));
  if (*(int *)(param_1 + 0x15c) == 0) {
    fVar5 = (float10)(*DAT_1002422c)(0,0x40000000);
    fVar14 = (float)(fVar5 * (float10)fVar14);
  }
  else if (*(int *)(param_1 + 0x15c) < 1) {
    fVar14 = 0.0;
  }
  auVar10 = ZEXT812(0);
  if (0.0 <= fVar14) {
    auVar10._4_8_ = 0;
    auVar10._0_4_ = fVar14;
  }
  auVar11._0_4_ = auVar10._0_4_ + *(float *)(param_1 + 300);
  auVar11._4_8_ = auVar10._4_8_;
  auVar11._12_4_ = 0;
  *(float *)(param_1 + 300) = auVar11._0_4_;
  FUN_10019d60();
  fVar5 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar6 = FUN_1001a2d0((double)(float)auVar11._0_8_);
  *(float *)(param_1 + 0x130) =
       (float)fVar6 * (float)fVar5 * ((auVar12._0_4_ * auVar12._0_4_ * auVar12._0_4_) / 500000.0) +
       *(float *)(param_1 + 0x130);
  iVar2 = (*DAT_10024228)(0);
  if (((iVar2 < 1) && (-1 < *(int *)(param_2 + 0x14))) &&
     ((0 < *(int *)(param_2 + 0x14) || (*(int *)(param_2 + 0x10) != 0)))) {
    auVar12._0_4_ = *(float *)(param_1 + 0x128);
    uVar13 = 0;
    if (0.0 < auVar12._0_4_) {
      fVar5 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      local_48 = (double)CONCAT44(uVar13,auVar12._0_4_);
      fVar8 = fVar7 - fVar8;
      auVar12 = ZEXT416((uint)fVar8);
      FUN_10019d60();
      fVar6 = FUN_1001a2d0((double)(float)auVar12._0_8_);
      dVar16 = 0.0;
      if (0.0 <= (double)fVar8) {
        dVar16 = (double)fVar8;
      }
      dVar16 = (double)(float)fVar6 *
               (double)(1.0 - *(float *)(param_3 + 0x30c)) * dVar16 * (double)(float)fVar5;
      if (dVar16 <= local_48) {
        local_48 = dVar16;
      }
      auVar12._0_4_ = (float)((double)*(float *)(param_1 + 0x130) + local_48);
      auVar11 = ZEXT416((uint)auVar12._0_4_);
      *(float *)(param_1 + 0x130) = auVar12._0_4_;
      fVar5 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      auVar12._4_12_ = auVar11._4_12_;
      auVar12._0_4_ = (float)auVar11._0_8_;
      auVar11 = auVar12;
      FUN_10019d60();
      fVar6 = FUN_1001a2d0((double)(float)auVar11._0_8_);
      if ((float)fVar5 * fVar7 * (float)fVar6 <= auVar12._0_4_) {
        auVar12._0_4_ = (float)fVar5 * fVar7 * (float)fVar6;
      }
      *(float *)(param_1 + 0x134) = auVar12._0_4_ + *(float *)(param_1 + 0x134);
      iVar2 = (*DAT_10024228)(0);
      if (*(float *)(param_1 + 0x130) < 1.0) {
        iVar3 = *(int *)(param_1 + 0x11c);
        if (((iVar3 <= *(int *)(param_1 + 0x114)) &&
            (((((iVar3 < *(int *)(param_1 + 0x114) ||
                (*(uint *)(param_1 + 0x118) < *(uint *)(param_1 + 0x110))) && (0.0 < fVar8)) &&
              (-1 < iVar3)) && ((0 < iVar3 || (*(uint *)(param_1 + 0x118) != 0)))))) && (iVar2 < 1))
        {
          *(float *)(param_1 + 0x130) = *(float *)(param_1 + 0x130) + 1.0;
        }
      }
      iVar2 = (*DAT_10024228)(0);
      if (*(float *)(param_1 + 0x134) < 1.0) {
        iVar3 = *(int *)(param_1 + 0x10c);
        if (((iVar3 <= *(int *)(param_1 + 0x114)) &&
            ((iVar3 < *(int *)(param_1 + 0x114) ||
             (*(uint *)(param_1 + 0x108) < *(uint *)(param_1 + 0x110))))) &&
           ((0.0 < fVar7 &&
            ((-1 < iVar3 && (((0 < iVar3 || (*(uint *)(param_1 + 0x108) != 0)) && (iVar2 < 1))))))))
        {
          *(float *)(param_1 + 0x134) = *(float *)(param_1 + 0x134) + 1.0;
        }
      }
    }
  }
  if (*(int *)(param_3 + 0xe4) != 0) {
    return;
  }
  if (*(int *)(param_3 + 0x374) < 1) {
    return;
  }
  auVar12._0_4_ = 0.0;
  fVar5 = (float10)(*DAT_1002422c)(0);
  iVar2 = (*DAT_10024228)(0);
  iVar3 = (*DAT_10024228)(0,100);
  iVar4 = (*DAT_10024228)(0,5);
  if ((*(int *)(param_2 + 0xc4) < 1) &&
     ((*(int *)(param_2 + 0xc4) < 0 || (*(int *)(param_2 + 0xc0) == 0)))) {
    if ((-1 < *(int *)(param_2 + 0xcc)) &&
       ((0 < *(int *)(param_2 + 0xcc) || (*(uint *)(param_2 + 200) != 0)))) {
      iVar1 = *(int *)(param_1 + 0x11c);
      if (((-1 < iVar1) &&
          (((0 < iVar1 || (*(uint *)(param_1 + 0x118) != 0)) &&
           (auVar11 = ZEXT416((uint)*(float *)(param_3 + 0x2f4)), 0.0 < *(float *)(param_3 + 0x2f4))
           ))) && (iVar4 < 1)) {
        lVar17 = FUN_10018970(*(uint *)(param_2 + 200),*(int *)(param_2 + 0xcc),
                              *(uint *)(param_1 + 0x118),iVar1);
        FUN_10019960((uint)lVar17,(uint)((ulonglong)lVar17 >> 0x20),*(uint *)(param_2 + 0x18),
                     *(uint *)(param_2 + 0x1c));
        FUN_10019d60();
        if (iVar2 < 1) {
          iVar2 = 5000;
        }
        else {
          iVar2 = 1;
          if (iVar3 < 5) {
            iVar2 = 100;
          }
        }
        if (30.0 <= (double)(float)fVar5 * auVar11._0_8_ * (double)*(float *)(param_3 + 0x2f4) *
                    (double)iVar2) {
          iVar2 = (*DAT_10024228)(3);
          auVar12._0_4_ = (float)iVar2 + 0.0;
        }
      }
    }
  }
  fVar5 = (float10)(*DAT_1002422c)(0);
  iVar2 = (*DAT_10024228)(0);
  iVar3 = (*DAT_10024228)(0,100);
  iVar4 = (*DAT_10024228)(0,0x14);
  if ((*(int *)(param_1 + 0x11c) < 1) &&
     ((*(int *)(param_1 + 0x11c) < 0 || (*(int *)(param_1 + 0x118) == 0)))) {
    if ((-1 < *(int *)(param_1 + 0x10c)) &&
       ((0 < *(int *)(param_1 + 0x10c) || (*(uint *)(param_1 + 0x108) != 0)))) {
      iVar1 = *(int *)(param_2 + 0xc4);
      if ((-1 < iVar1) && ((0 < iVar1 || (*(uint *)(param_2 + 0xc0) != 0)))) {
        auVar11 = ZEXT816(0);
        if ((0 < iVar4) || (*(float *)(param_3 + 0x2f4) <= 0.0)) goto LAB_10005e58;
        lVar17 = FUN_10018970(*(uint *)(param_2 + 0xc0),iVar1,*(uint *)(param_1 + 0x108),
                              *(int *)(param_1 + 0x10c));
        FUN_10019960((uint)lVar17,(uint)((ulonglong)lVar17 >> 0x20),*(uint *)(param_2 + 0x18),
                     *(uint *)(param_2 + 0x1c));
        FUN_10019d60();
        if (iVar2 < 1) {
          iVar2 = 5000;
        }
        else {
          iVar2 = 1;
          if (iVar3 < 5) {
            iVar2 = 100;
          }
        }
        if (30.0 <= (double)(float)fVar5 * auVar11._0_8_ * (double)*(float *)(param_3 + 0x2f4) *
                    (double)iVar2) {
          iVar2 = (*DAT_10024228)(3,6);
          auVar11 = ZEXT416((uint)((float)iVar2 + 0.0));
          goto LAB_10005e58;
        }
      }
    }
  }
  auVar11 = ZEXT816(0);
LAB_10005e58:
  *(float *)(param_1 + 300) = auVar11._0_4_ + *(float *)(param_1 + 300);
  *(float *)(param_1 + 0x88) = *(float *)(param_1 + 0x88) + auVar12._0_4_;
  return;
}



void __cdecl LocalDiseaseApeLabUpdate(int param_1,int param_2,float param_3,float param_4)

{
  int iVar1;
  float10 fVar2;
  float10 fVar3;
  float fVar4;
  double dVar5;
  undefined1 auVar6 [16];
  float fVar7;
  float fVar8;
  float fVar9;
  undefined4 uVar10;
  
                    // 0x5e90  25  LocalDiseaseApeLabUpdate
  fVar7 = param_3;
  if (*(int *)((int)param_3 + 0x160) == 0) {
    uVar10 = 1;
  }
  else if (*(int *)((int)param_3 + 0x160) < 3) {
    uVar10 = 2;
  }
  else {
    uVar10 = 3;
  }
  iVar1 = (*DAT_10024228)(0,uVar10);
  if ((int)param_4 < 1) {
    param_3 = 0.0;
    param_4 = 0.0;
    fVar9 = *(float *)(param_2 + 0xf4) + (float)iVar1;
    *(float *)(param_2 + 0xf4) = fVar9;
    fVar4 = *(float *)((int)fVar7 + 0x270) / 50.0;
    fVar8 = 0.01;
    if (0.01 <= fVar4) {
      fVar8 = fVar4;
    }
    fVar8 = fVar8 * ((fVar9 * fVar9 * fVar9) / 10000.0);
    *(float *)(param_2 + 0xf8) = fVar8;
    if ((*(int *)(param_1 + 0x10c) < 0) ||
       ((*(int *)(param_1 + 0x10c) < 1 && (*(int *)(param_1 + 0x108) == 0)))) {
      fVar4 = 0.0;
      if ((-1 < *(int *)(param_1 + 0x11c)) &&
         ((0 < *(int *)(param_1 + 0x11c) || (*(int *)(param_1 + 0x118) != 0)))) {
        fVar2 = (float10)(*DAT_1002422c)(0,fVar8 + 2.0);
        fVar8 = (float)fVar2;
        fVar4 = param_4;
        if (*(float *)((int)fVar7 + 0x30c) <= fVar8 && fVar8 != *(float *)((int)fVar7 + 0x30c)) {
          if (*(int *)(param_2 + 0xe4) == 1) {
            fVar8 = *(float *)(param_2 + 0xf8) * 0.1;
            *(float *)(param_2 + 0xf8) = fVar8;
          }
          auVar6 = ZEXT416((uint)fVar8);
          fVar2 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
          fVar3 = (float10)(*DAT_1002422c)(0x3ecccccd,0x40000000);
          FUN_10019d60();
          param_4 = (float)auVar6._0_8_ * 0.05 * (float)fVar2 * *(float *)(param_2 + 0xf8);
          if ((float)fVar3 * 120.0 <= param_4) {
            param_4 = (float)fVar3 * 120.0;
          }
          if (param_4 <= 1.0) {
            param_4 = 1.0;
          }
          fVar4 = *(float *)(param_2 + 0xf4);
          if (fVar4 < 20.0) {
            fVar4 = fVar4 / 20.0;
            param_4 = param_4 * fVar4;
          }
          auVar6 = ZEXT416((uint)fVar4);
          if (1.0 < param_4) {
            fVar2 = (float10)(*DAT_1002422c)(0,0x3f800000);
            FUN_10019d60();
            fVar4 = (float)auVar6._0_8_ * 0.005 * (float)fVar2;
            if (param_4 <= fVar4) {
              param_4 = fVar4;
            }
          }
          fVar4 = *(float *)(param_2 + 0x30) * 2.0;
          if (1.0 <= fVar4) {
            fVar4 = 1.0;
          }
          if (fVar4 <= 0.1) {
            fVar4 = 0.1;
          }
          *(float *)(param_1 + 0x50) =
               *(float *)((int)fVar7 + 0x35c) * *(float *)(param_2 + 0xf8) * fVar4 +
               *(float *)(param_1 + 0x50);
          fVar4 = param_4 + 0.0;
        }
      }
    }
    else {
      dVar5 = (double)(ulonglong)(uint)(fVar8 * 0.5);
      *(float *)(param_2 + 0xf8) = fVar8 * 0.5;
      fVar2 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
      fVar3 = (float10)(*DAT_1002422c)(0x3f000000,0x40000000);
      FUN_10019d60();
      param_3 = (float)dVar5 * 0.1 * (float)fVar2 * *(float *)(param_2 + 0xf8);
      if ((float)fVar3 * 1000.0 <= param_3) {
        param_3 = (float)fVar3 * 1000.0;
      }
      if (param_3 <= 1.0) {
        param_3 = 1.0;
      }
      fVar4 = *(float *)(param_2 + 0xf4);
      if (fVar4 < 20.0) {
        fVar4 = fVar4 / 20.0;
        param_3 = param_3 * fVar4;
      }
      if (*(int *)(param_2 + 0xe4) == 1) {
        param_3 = param_3 * 0.5;
        fVar4 = param_3;
      }
      dVar5 = (double)(ulonglong)(uint)fVar4;
      fVar2 = (float10)(*DAT_1002422c)(0,0x3f800000);
      FUN_10019d60();
      fVar4 = (float)dVar5 * 0.005 * (float)fVar2;
      if (param_3 <= fVar4) {
        param_3 = fVar4;
      }
      fVar4 = *(float *)(param_2 + 0x30) * 2.0;
      if (1.0 <= fVar4) {
        fVar4 = 1.0;
      }
      if (fVar4 <= 0.1) {
        fVar4 = 0.1;
      }
      fVar4 = *(float *)((int)fVar7 + 0x35c) * *(float *)(param_2 + 0xf8) * fVar4;
      if (*(int *)(param_2 + 0xe4) == 1) {
        fVar4 = fVar4 * 0.5;
      }
      param_3 = param_3 + 0.0;
      *(float *)(param_1 + 0x50) = *(float *)(param_1 + 0x50) + fVar4;
      fVar4 = param_4;
    }
    fVar7 = 0.0;
    if (0.0 <= fVar4) {
      fVar7 = fVar4;
    }
    fVar4 = 0.0;
    if (0.0 <= param_3) {
      fVar4 = param_3;
    }
    *(float *)(param_1 + 0x130) = fVar7 + *(float *)(param_1 + 0x130);
    *(float *)(param_1 + 0x134) = fVar4 + *(float *)(param_1 + 0x134);
    return;
  }
  fVar7 = *(float *)(param_2 + 0xf4) + (float)iVar1;
  *(float *)(param_2 + 0xf4) = fVar7;
  fVar7 = (fVar7 * fVar7) / 200.0;
  *(float *)(param_2 + 0xf8) = fVar7;
  *(float *)(param_1 + 0x50) = *(float *)((int)param_3 + 0x35c) * fVar7 + *(float *)(param_1 + 0x50)
  ;
  return;
}



void __cdecl LocalDiseaseApeRampageUpdate(int param_1,int param_2,int param_3)

{
  uint uVar1;
  uint uVar2;
  int iVar4;
  int iVar5;
  uint uVar6;
  int iVar7;
  int iVar8;
  void *extraout_ECX;
  void *extraout_ECX_00;
  void *extraout_ECX_01;
  float10 fVar9;
  float fVar10;
  double dVar11;
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  double dVar12;
  undefined1 auVar15 [16];
  float fVar16;
  double dVar17;
  double dVar18;
  double dVar19;
  double dVar20;
  float local_30;
  float local_2c;
  float local_28;
  uint uVar3;
  
                    // 0x6350  26  LocalDiseaseApeRampageUpdate
  local_2c = 0.0;
  uVar1 = *(uint *)(param_1 + 0x20);
  uVar2 = *(uint *)(param_1 + 0x10);
  uVar3 = *(uint *)(param_1 + 0x10);
  iVar4 = *(int *)(param_1 + 0x24);
  iVar5 = *(int *)(param_1 + 0x14);
  fVar10 = 1.0 - (*(float *)(param_1 + 0x60) / 100.0) * 3.0;
  fVar16 = 0.01;
  if (0.01 <= fVar10) {
    fVar16 = fVar10;
  }
  fVar10 = *(float *)(param_2 + 0x30);
  auVar15 = ZEXT416((uint)fVar10);
  fVar10 = ((*(float *)(param_3 + 0x328) * *(float *)(param_2 + 0x34) + *(float *)(param_1 + 0x150))
            * fVar10 * fVar10 * fVar10) / 10.0;
  fVar9 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f800000);
  FUN_10019d60();
  auVar15._0_8_ = (double)(float)auVar15._0_8_;
  FUN_10019d90(extraout_ECX);
  auVar13._4_12_ = auVar15._4_12_;
  auVar13._0_4_ = (float)auVar15._0_8_ * fVar16;
  auVar15 = auVar13;
  FUN_10019d60();
  dVar11 = (double)(float)auVar15._0_8_;
  FUN_10019d90(extraout_ECX_00);
  fVar16 = (auVar13._0_4_ + (float)dVar11) * fVar10 * fVar10 * (float)fVar9;
  *(float *)(param_1 + 0x18c) = fVar16;
  if (*(int *)(param_2 + 0x48) != 0) {
    *(float *)(param_1 + 0x18c) = fVar16 * 0.9;
  }
  if (*(int *)(param_2 + 0x44) != 0) {
    *(float *)(param_1 + 0x18c) = *(float *)(param_1 + 0x18c) * 1.1;
  }
  if ((*(int *)(param_1 + 0x11c) < 0) ||
     (((*(int *)(param_1 + 0x11c) < 1 && (*(uint *)(param_1 + 0x118) < 0x14)) ||
      (auVar14._0_8_ = (double)*(float *)(param_1 + 0x140), auVar14._8_8_ = 0, auVar14._0_8_ < 0.001
      )))) {
    fVar16 = *(float *)(param_1 + 0x18c) * 2.0;
    auVar14 = ZEXT416((uint)fVar16);
    *(float *)(param_1 + 0x18c) = fVar16;
  }
  fVar9 = (float10)(*DAT_1002422c)(0x3f19999a,0x3f99999a);
  FUN_10019d60();
  dVar11 = (double)(float)auVar14._0_8_;
  FUN_10019d90(extraout_ECX_01);
  fVar16 = (float)dVar11 * (float)dVar11 * *(float *)(param_3 + 0x300) * (float)fVar9;
  *(float *)(param_1 + 400) = fVar16;
  if (*(int *)(param_2 + 0xe4) == 1) {
    *(float *)(param_1 + 400) = fVar16 * 1.2;
  }
  if (*(int *)(param_2 + 0x50) != 0) {
    *(float *)(param_1 + 400) = *(float *)(param_1 + 400) * 1.05;
  }
  iVar7 = (*DAT_10024228)(0,(int)*(float *)(param_1 + 400));
  iVar8 = (*DAT_10024228)(0,(int)*(float *)(param_1 + 0x18c));
  if (((iVar7 < iVar8) || (*(int *)(param_1 + 0x11c) < 0)) ||
     ((*(int *)(param_1 + 0x11c) < 1 && (*(uint *)(param_1 + 0x118) < 0x15)))) {
    local_30 = 0.5;
    local_28 = 3.5;
  }
  else {
    local_30 = 2.0;
    local_28 = 1.0;
  }
  fVar16 = 0.0;
  fVar10 = *(float *)(param_1 + 0x18c) / 900.0;
  if (1.0 <= fVar10) {
    fVar10 = 1.0;
  }
  if (0.0 < fVar10) {
    fVar16 = fVar10;
  }
  fVar10 = *(float *)(param_1 + 400) / 340.0;
  *(float *)(param_1 + 0x18c) = (1.0 - fVar16) * 0.01 + fVar16;
  if (1.0 <= fVar10) {
    fVar10 = 1.0;
  }
  if (fVar10 <= 0.0) {
    fVar10 = 0.0;
  }
  *(float *)(param_1 + 400) = (1.0 - fVar10) * 0.01 + fVar10;
  fVar9 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
  fVar16 = *(float *)(param_2 + 0x30) * 2.0;
  if (1.0 <= fVar16) {
    fVar16 = 1.0;
  }
  if (fVar16 <= 0.1) {
    fVar16 = 0.1;
  }
  *(float *)(param_1 + 0x50) = *(float *)(param_3 + 0x35c) * (float)fVar9 * 0.05 * fVar16;
  fVar16 = *(float *)(param_1 + 300) * 1.1;
  auVar15 = ZEXT416((uint)fVar16);
  *(float *)(param_1 + 300) = fVar16;
  iVar7 = (*DAT_10024228)(0,100);
  iVar8 = (*DAT_10024228)(0,10);
  fVar9 = (float10)(*DAT_1002422c)(0,0x3f800000);
  if ((iVar7 < 1) || ((iVar8 < 1 && (0 < *(int *)(param_3 + 0x338))))) {
    FUN_10019d60();
    dVar12 = (double)(float)fVar9;
    dVar11 = (double)((float)auVar15._0_8_ * *(float *)(param_1 + 400)) * 0.01 * dVar12;
    FUN_10019d60();
    if (dVar12 * 0.001 <= dVar11) {
      dVar11 = dVar12 * 0.001;
    }
    if (dVar11 <= 0.0) {
      dVar11 = 0.0;
    }
    local_2c = (float)(dVar11 + 0.0);
    auVar15 = ZEXT416((uint)local_2c);
  }
  iVar7 = (*DAT_10024228)(0,100);
  iVar8 = (*DAT_10024228)(0,10);
  fVar9 = (float10)(*DAT_1002422c)(0,0x3f800000);
  if ((iVar7 < 1) || ((iVar8 < 1 && (0 < *(int *)(param_3 + 0x338))))) {
    dVar12 = (double)*(float *)(param_3 + 0x30c);
    dVar11 = 1.1 - dVar12;
    FUN_10019d60();
    dVar11 = dVar11 * (double)((float)dVar12 * *(float *)(param_1 + 0x18c)) * 0.01 *
                      (double)(float)fVar9;
    dVar12 = dVar11;
    FUN_10019d60();
    if (dVar12 * 0.001 <= dVar11) {
      dVar11 = dVar12 * 0.001;
    }
    if (dVar11 <= 0.0) {
      dVar11 = 0.0;
    }
    fVar16 = (float)((double)*(float *)(param_1 + 0x130) + dVar11);
    auVar15 = ZEXT416((uint)fVar16);
    *(float *)(param_1 + 0x130) = fVar16;
  }
  iVar7 = *(int *)(param_1 + 0x178);
  if (iVar7 == 1) {
    iVar7 = (*DAT_10024228)(0,2);
    auVar15 = ZEXT416((uint)(float)iVar7);
    *(float *)(param_2 + 0xf4) =
         *(float *)(param_2 + 0xf4) -
         (*(float *)(param_2 + 0xf4) * *(float *)(param_1 + 400) * local_30 + (float)iVar7);
    fVar9 = (float10)(*DAT_1002422c)(0,0x3f800000);
    uVar6 = (*(int *)(param_1 + 0x168) + 1) / 7;
    FUN_10018970(uVar6,(int)uVar6 >> 0x1f,*(uint *)(param_2 + 0x10),*(int *)(param_2 + 0x14));
    FUN_10019d60();
    dVar17 = (double)((float)auVar15._0_8_ * *(float *)(param_1 + 0x18c)) * 0.01 *
             (double)(float)fVar9 * (double)local_28;
    dVar12 = (double)*(float *)(param_3 + 0x30c) * 0.7;
    dVar18 = 1.1 - dVar12;
    FUN_10019d60();
    dVar12 = dVar12 * 0.05;
    dVar11 = (1.0 - (double)*(float *)(param_1 + 400) * 0.5) * dVar17 * dVar18;
    if (dVar12 <= dVar11) {
      dVar11 = dVar12;
    }
    dVar19 = 0.0;
    if ((0.0 < dVar11) &&
       (dVar19 = (1.0 - (double)*(float *)(param_1 + 400) * 0.5) * dVar17 * dVar18, dVar12 <= dVar19
       )) {
      dVar19 = dVar12;
    }
    fVar16 = (float)((double)*(float *)(param_1 + 0x130) + dVar19);
    auVar15 = ZEXT416((uint)fVar16);
    *(float *)(param_1 + 0x130) = fVar16;
    fVar9 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
    iVar7 = (*DAT_10024228)(0,100);
    uVar6 = (*(int *)(param_1 + 0x168) + 1) / 7;
    FUN_10018970(uVar6,(int)uVar6 >> 0x1f,*(uint *)(param_1 + 0x118),*(int *)(param_1 + 0x11c));
    FUN_10019d60();
    fVar16 = (float)auVar15._0_8_ * *(float *)(param_1 + 400) * 0.1 * (float)fVar9;
    if ((float)iVar7 + 50.0 <= fVar16) {
      fVar16 = (float)iVar7 + 50.0;
    }
    if (fVar16 <= 1.0) {
      fVar16 = 1.0;
    }
    local_2c = local_2c + fVar16;
    if (1.0 < local_28) {
      *(float *)(param_1 + 0x130) = *(float *)(param_1 + 0x130) + 1.0;
    }
    *(float *)(param_1 + 0x194) = *(float *)(param_1 + 400) * 0.4 + *(float *)(param_1 + 0x194);
    auVar15 = ZEXT416((uint)*(float *)(param_3 + 0x2f4));
    if (0.0 < *(float *)(param_3 + 0x2f4)) {
      *(float *)(param_1 + 0x88) = *(float *)(param_1 + 0x88) + 1.0;
      fVar16 = local_30 * 0.1 + *(float *)(param_2 + 0x7c);
      auVar15 = ZEXT416((uint)fVar16);
      *(float *)(param_2 + 0x7c) = fVar16;
    }
  }
  else if (iVar7 == 2) {
    *(float *)(param_1 + 300) = local_30 * 2.0 * *(float *)(param_1 + 300);
    *(float *)(param_1 + 0x194) = *(float *)(param_1 + 400) * 0.07 + *(float *)(param_1 + 0x194);
    auVar15 = ZEXT416((uint)*(float *)(param_3 + 0x2f4));
    if (0.0 < *(float *)(param_3 + 0x2f4)) {
      fVar16 = *(float *)(param_1 + 0x88) + 1.0;
      auVar15 = ZEXT416((uint)fVar16);
      *(float *)(param_1 + 0x88) = fVar16;
    }
  }
  else if ((iVar7 == 3) && (0 < *(int *)(param_3 + 0x338))) {
    fVar9 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
    FUN_10019d60();
    dVar12 = (double)local_30;
    dVar11 = (double)((float)auVar15._0_8_ * *(float *)(param_1 + 400)) * 0.1 * (double)(float)fVar9
             * dVar12;
    FUN_10019d60();
    if (dVar12 * 0.03 <= dVar11) {
      dVar11 = dVar12 * 0.03;
    }
    if (dVar11 <= 1.0) {
      dVar11 = 1.0;
    }
    local_2c = (float)((double)local_2c + dVar11);
    fVar16 = *(float *)(param_3 + 0x2f4);
    if (0.0 < fVar16) {
      *(float *)(param_1 + 0x88) = (local_30 + 1.2) * *(float *)(param_1 + 0x88) + 1.0;
      fVar16 = local_30 * 0.15 + *(float *)(param_2 + 0x7c);
      auVar15 = ZEXT416((uint)fVar16);
      *(float *)(param_2 + 0x7c) = fVar16;
      fVar9 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
      FUN_10019d60();
      dVar12 = (double)local_30;
      dVar11 = (double)((float)auVar15._0_8_ * *(float *)(param_1 + 400)) * 0.02 *
               (double)(float)fVar9 * dVar12;
      FUN_10019d60();
      if (dVar12 * 0.07 <= dVar11) {
        dVar11 = dVar12 * 0.07;
      }
      if (dVar11 <= 1.0) {
        dVar11 = 1.0;
      }
      fVar16 = (float)((double)*(float *)(param_1 + 0x88) + dVar11);
      *(float *)(param_1 + 0x88) = fVar16;
    }
    auVar15 = ZEXT416((uint)fVar16);
    fVar9 = (float10)(*DAT_1002422c)(0x3e4ccccd,0x3f800000);
    FUN_10019d60();
    dVar17 = (double)((float)auVar15._0_8_ * *(float *)(param_1 + 0x18c)) * 0.01 *
             (double)(float)fVar9 * (double)local_28;
    dVar12 = (double)*(float *)(param_3 + 0x30c) * 0.5;
    dVar18 = 1.2 - dVar12;
    FUN_10019d60();
    dVar19 = dVar12 * 0.11;
    dVar11 = (1.0 - (double)*(float *)(param_1 + 400) * 0.5) * dVar17 * dVar18;
    if (dVar19 <= dVar11) {
      dVar11 = dVar19;
    }
    dVar20 = 1.0;
    if ((1.0 < dVar11) &&
       (dVar20 = (1.0 - (double)*(float *)(param_1 + 400) * 0.5) * dVar17 * dVar18, dVar19 <= dVar20
       )) {
      dVar20 = dVar19;
    }
    fVar16 = (float)(dVar20 + 1.0 + (double)*(float *)(param_1 + 0x130));
    *(float *)(param_1 + 0x130) = fVar16;
    if ((80.0 < *(float *)(param_1 + 0x150) * *(float *)(param_2 + 0x30)) && (1.0 < local_28)) {
      if ((*(int *)(param_1 + 0x11c) <= *(int *)(param_2 + 0x14)) &&
         ((*(int *)(param_1 + 0x11c) < *(int *)(param_2 + 0x14) ||
          (*(uint *)(param_1 + 0x118) < *(uint *)(param_2 + 0x10))))) {
        dVar17 = (double)*(float *)(param_3 + 0x30c) * 0.3;
        dVar11 = 1.2 - dVar17;
        FUN_10019d60();
        dVar11 = dVar11 * (double)((float)dVar17 * *(float *)(param_1 + 0x18c));
        if (dVar12 * 0.4 <= dVar11) {
          dVar11 = dVar12 * 0.4;
        }
        if (dVar11 <= 1.0) {
          dVar11 = 1.0;
        }
        *(float *)(param_1 + 0x130) = (float)(dVar11 + 1.0 + (double)fVar16);
      }
    }
    fVar16 = local_30 * *(float *)(param_1 + 400) + *(float *)(param_1 + 0x194);
    auVar15 = ZEXT416((uint)fVar16);
    *(float *)(param_1 + 0x194) = fVar16;
  }
  uVar6 = *(uint *)(param_2 + 0x14);
  fVar16 = 1.0;
  if ((-1 < (int)uVar6) && ((0 < (int)uVar6 || (*(uint *)(param_2 + 0x10) != 0)))) {
    FUN_10019960(uVar1 + uVar3,iVar4 + iVar5 + (uint)CARRY4(uVar1,uVar2),*(uint *)(param_2 + 0x10),
                 uVar6);
    FUN_10019d60();
    fVar16 = (float)auVar15._0_8_;
  }
  *(float *)(param_1 + 0x8c) = fVar16 * local_2c + *(float *)(param_1 + 0x8c);
  uVar1 = *(uint *)(param_2 + 0x24);
  if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (*(uint *)(param_2 + 0x20) != 0)))) {
    local_2c = (1.0 - fVar16) * local_2c;
    auVar15 = ZEXT416((uint)local_2c);
    FUN_10019960(*(uint *)(param_2 + 200),*(uint *)(param_2 + 0xcc),*(uint *)(param_2 + 0x20),uVar1)
    ;
    FUN_10019d60();
    fVar10 = (float)auVar15._0_8_ * local_2c;
    local_2c = (1.0 - (float)auVar15._0_8_) * local_2c;
    fVar16 = 0.0;
    if (0.0 <= fVar10) {
      fVar16 = fVar10;
    }
    fVar10 = 0.0;
    if (0.0 <= local_2c) {
      fVar10 = local_2c;
    }
    *(float *)(param_1 + 0x14c) = fVar16 + *(float *)(param_1 + 0x14c);
    *(float *)(param_1 + 0x148) = fVar10 + *(float *)(param_1 + 0x148);
  }
  return;
}



void __cdecl LocalDiseaseApeActivityUpdate(int param_1,int param_2,int param_3,uint param_4)

{
  uint uVar1;
  float fVar2;
  float fVar3;
  double in_XMM0_Qa;
  float fVar4;
  
                    // 0x7190  24  LocalDiseaseApeActivityUpdate
  uVar1 = *(uint *)(param_2 + 0xdc);
  if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (*(uint *)(param_2 + 0xd8) != 0)))) {
    FUN_10019960(param_4,(int)param_4 >> 0x1f,*(uint *)(param_2 + 0xd8),uVar1);
    FUN_10019d60();
    *(float *)(param_1 + 0x158) =
         (float)in_XMM0_Qa * *(float *)(param_1 + 0x184) * (1.1 - *(float *)(param_3 + 0x30c)) +
         *(float *)(param_1 + 0x158);
  }
  fVar4 = *(float *)(param_1 + 0x194) * 100.0 + *(float *)(param_1 + 0x158);
  *(float *)(param_1 + 0x158) = fVar4;
  fVar2 = *(float *)(param_1 + 0x48);
  if (*(float *)(param_1 + 0x48) <= *(float *)(param_3 + 0x270)) {
    fVar2 = *(float *)(param_3 + 0x270);
  }
  fVar3 = 50.0;
  if (fVar2 <= 50.0) {
    fVar3 = fVar2;
  }
  if ((*(int *)(param_3 + 0x338) < 1) || (fVar3 < 8.0)) {
    fVar3 = 0.0;
  }
  else {
    fVar3 = *(float *)(param_1 + 0x184) * fVar3;
  }
  if (fVar4 <= 0.0) {
    fVar4 = 0.0;
  }
  *(float *)(param_1 + 0x154) = fVar4;
  if (0 < *(int *)(param_3 + 0x38c)) {
    fVar4 = fVar4 * *(float *)(param_2 + 0x34);
    *(float *)(param_1 + 0x150) = fVar4;
    if (100.0 <= fVar4) {
      fVar4 = 100.0;
    }
    if (fVar4 <= 0.0) {
      fVar4 = 0.0;
    }
    if (fVar4 <= fVar3) {
      fVar4 = fVar3;
    }
    *(float *)(param_1 + 0x150) = fVar4;
    *(float *)(param_3 + 0x368) =
         *(float *)(param_1 + 0x194) * *(float *)(param_2 + 0x34) * 10.0 +
         *(float *)(param_3 + 0x368);
  }
  return;
}



undefined4 __cdecl AirTransfer(int param_1,int param_2,undefined4 param_3,int param_4)

{
  float fVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  undefined1 in_XMM0 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  float local_8;
  
                    // 0x7300  2  AirTransfer
  if (*(int *)(param_1 + 0x2b8) == 8) {
    fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
    local_8 = (float)fVar4;
    iVar2 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,100);
    if (iVar2 < 1) {
      iVar2 = 5000;
    }
    else {
      iVar2 = 1;
      if (iVar3 < 1) {
        iVar2 = 100;
      }
    }
  }
  else {
    fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x40000000);
    local_8 = (float)fVar4;
    iVar2 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,100);
    in_XMM0._0_12_ = ZEXT812(0x3f800000);
    in_XMM0._12_4_ = 0;
    if (1.0 <= (float)iVar2) {
      in_XMM0._0_12_ = ZEXT812(0x40a00000);
      in_XMM0._12_4_ = 0;
      iVar2 = 1;
      if ((float)iVar3 < 5.0) {
        iVar2 = 100;
      }
    }
    else {
      iVar2 = 5000;
    }
  }
  FUN_10019d60();
  auVar5._4_12_ = in_XMM0._4_12_;
  auVar5._0_4_ = (float)in_XMM0._0_8_;
  auVar6 = auVar5;
  FUN_10019d60();
  fVar1 = 12.0 - *(float *)(param_4 + 0x5c) / 10.0;
  if (fVar1 <= 1.0) {
    fVar1 = 1.0;
  }
  if (((auVar5._0_4_ / (float)auVar6._0_8_) * 100.0 * *(float *)(param_1 + 0x48) *
       *(float *)(param_1 + 0x118) * local_8 * (float)iVar2 < fVar1) &&
     ((*(int *)(param_1 + 0x2b8) != 8 || (*(float *)(param_2 + 0x74) <= 0.9999)))) {
    return 0;
  }
  return 1;
}



undefined4 __cdecl SeaTransfer(int param_1,int param_2,undefined4 param_3,int param_4)

{
  float fVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  undefined1 in_XMM0 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  float local_8;
  
                    // 0x74b0  37  SeaTransfer
  if (*(int *)(param_1 + 0x2b8) == 8) {
    fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
    local_8 = (float)fVar4;
    iVar2 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,100);
    if (iVar2 < 1) {
      iVar2 = 5000;
    }
    else {
      iVar2 = 1;
      if (iVar3 < 1) {
        iVar2 = 100;
      }
    }
  }
  else {
    fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x40000000);
    local_8 = (float)fVar4;
    iVar2 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,100);
    if (iVar2 < 1) {
      iVar2 = 5000;
    }
    else {
      iVar2 = 1;
      if (iVar3 < 5) {
        iVar2 = 100;
      }
    }
  }
  FUN_10019d60();
  auVar5._4_12_ = in_XMM0._4_12_;
  auVar5._0_4_ = (float)in_XMM0._0_8_;
  auVar6 = auVar5;
  FUN_10019d60();
  fVar1 = 10.0 - *(float *)(param_4 + 0x5c) / 10.0;
  if (fVar1 <= 1.0) {
    fVar1 = 1.0;
  }
  if (((auVar5._0_4_ / (float)auVar6._0_8_) * 100.0 * *(float *)(param_1 + 0x4c) *
       *(float *)(param_1 + 0x114) * local_8 * (float)iVar2 < fVar1) &&
     ((*(int *)(param_1 + 0x2b8) != 8 || (*(float *)(param_2 + 0x74) <= 0.9999)))) {
    return 0;
  }
  return 1;
}



bool __cdecl ZombieTransfer(int param_1,int param_2,undefined4 param_3,int param_4)

{
  int iVar1;
  int iVar2;
  float10 fVar3;
  float fVar4;
  float fVar5;
  undefined1 auVar7 [16];
  undefined1 auVar6 [16];
  
                    // 0x7630  45  ZombieTransfer
  fVar4 = *(float *)(param_2 + 0xbc) * *(float *)(param_4 + 0xbc);
  auVar6 = ZEXT416((uint)fVar4);
  fVar3 = (float10)(*DAT_1002422c)(0,0x40000000);
  iVar1 = (*DAT_10024228)(0,100);
  FUN_10019d60();
  auVar7._4_12_ = auVar6._4_12_;
  auVar7._0_4_ = (float)auVar6._0_8_ * 100.0;
  auVar6 = auVar7;
  FUN_10019d60();
  iVar2 = 1;
  if (iVar1 < 1) {
    iVar2 = 1000;
  }
  fVar5 = 13.0 - *(float *)(param_2 + 0x60);
  if (fVar5 <= 1.0) {
    fVar5 = 1.0;
  }
  return fVar5 <= (auVar7._0_4_ / (float)auVar6._0_8_) * *(float *)(param_1 + 0x50) *
                  *(float *)(param_1 + 0x110) * fVar4 * (float)fVar3 * (float)iVar2;
}



undefined4 __cdecl
LandTransfer(int param_1,int param_2,undefined4 param_3,int param_4,undefined4 param_5,int param_6)

{
  float fVar1;
  float fVar2;
  int iVar3;
  int iVar4;
  float10 fVar5;
  float fVar6;
  float fVar7;
  double dVar8;
  undefined1 auVar9 [16];
  
                    // 0x7710  22  LandTransfer
  fVar6 = *(float *)(param_2 + 0xbc) * *(float *)(param_4 + 0xbc);
  auVar9 = ZEXT416((uint)fVar6);
  fVar5 = (float10)(*DAT_1002422c)(0,0x40000000);
  iVar3 = (*DAT_10024228)(0,100);
  FUN_10019d60();
  dVar8 = auVar9._0_8_;
  FUN_10019d60();
  fVar1 = *(float *)(param_1 + 0x50);
  fVar2 = *(float *)(param_1 + 0x110);
  iVar4 = 1;
  if (iVar3 < 1) {
    iVar4 = 1000;
  }
  iVar3 = (*DAT_10024228)(0,10);
  fVar7 = 13.0 - *(float *)(param_2 + 0x5c);
  if (fVar7 <= 1.0) {
    fVar7 = 1.0;
  }
  if ((fVar7 <= (((float)dVar8 * 100.0) / (float)auVar9._0_8_) * fVar1 * fVar2 * fVar6 *
                (float)fVar5 * (float)iVar4) && (iVar3 < param_6)) {
    return 1;
  }
  return 0;
}



undefined4 __cdecl ApeTransfer(int param_1,int param_2,undefined4 param_3,int param_4,int param_5)

{
  float fVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  float10 fVar5;
  float fVar6;
  double in_XMM0_Qa;
  float fVar7;
  
                    // 0x7830  4  ApeTransfer
  if ((-1 < *(int *)(param_5 + 0xdc)) &&
     ((0 < *(int *)(param_5 + 0xdc) || (*(int *)(param_5 + 0xd8) != 0)))) {
    fVar5 = (float10)(*DAT_1002422c)(0,0x40000000);
    iVar2 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,100);
    if (iVar2 < 1) {
      iVar2 = 1000;
    }
    else {
      iVar2 = 1;
      if (iVar3 < 2) {
        iVar2 = 100;
      }
    }
    FUN_10019d60();
    fVar7 = (float)in_XMM0_Qa;
    FUN_10019d60();
    fVar6 = *(float *)(param_1 + 0x2f8);
    fVar1 = *(float *)(param_2 + 0x170);
    uVar4 = (*DAT_10024228)(0,100);
    iVar3 = (*DAT_10024228)(0,0xd);
    fVar6 = 100.0 - (fVar6 / 100.0) * fVar1;
    if (fVar6 <= 20.0) {
      fVar6 = 20.0;
    }
    if (fVar6 <= (fVar7 / (float)in_XMM0_Qa) * 100.0 * (float)fVar5 * (float)iVar2) {
      if (((int)uVar4 >> 0x1f <= *(int *)(param_4 + 0x11c)) &&
         ((((int)uVar4 >> 0x1f < *(int *)(param_4 + 0x11c) || (uVar4 < *(uint *)(param_4 + 0x118)))
          && (iVar3 < 1)))) {
        return 1;
      }
    }
  }
  return 0;
}



void __cdecl LocalDiseaseUpdate_Vampire(int param_1,int param_2,int param_3)

{
  double dVar1;
  float in_XMM0_Da;
  float fVar2;
  float fVar3;
  undefined4 in_XMM0_Db;
  undefined4 uVar4;
  undefined4 uVar5;
  
                    // 0x7990  33  LocalDiseaseUpdate_Vampire
  if (*(int *)(param_2 + 0x90) == 0) {
    *(undefined4 *)(param_1 + 0xbc) = 0x3d4ccccd;
  }
  else {
    *(undefined4 *)(param_1 + 0xbc) = 0x3f800000;
  }
  if (*(int *)(param_3 + 8) != 0) {
    in_XMM0_Db = 0;
    in_XMM0_Da = *(float *)(param_1 + 0xbc) * 3.0;
    *(float *)(param_1 + 0xbc) = in_XMM0_Da;
  }
  FUN_10019d60();
  dVar1 = (double)CONCAT44(in_XMM0_Db,in_XMM0_Da);
  FUN_10019d60();
  fVar2 = (float)(dVar1 / (double)CONCAT44(in_XMM0_Db,in_XMM0_Da));
  uVar4 = 0;
  *(float *)(param_1 + 0x70) = fVar2;
  FUN_10019d60();
  dVar1 = (double)CONCAT44(uVar4,fVar2);
  FUN_10019d60();
  fVar2 = (float)(dVar1 / (double)CONCAT44(uVar4,fVar2));
  uVar4 = 0;
  *(float *)(param_1 + 0x74) = fVar2;
  FUN_10019d60();
  dVar1 = (double)CONCAT44(uVar4,fVar2);
  FUN_10019d60();
  fVar2 = (float)(dVar1 / (double)CONCAT44(uVar4,fVar2));
  uVar4 = 0;
  *(float *)(param_1 + 0x78) = fVar2;
  FUN_10019d60();
  dVar1 = (double)CONCAT44(uVar4,fVar2);
  fVar2 = (float)dVar1;
  FUN_10019d60();
  fVar2 = (float)(double)CONCAT44(uVar4,fVar2);
  *(float *)(param_1 + 0x120) = (float)dVar1 / fVar2;
  FUN_10019d60();
  dVar1 = (double)CONCAT44(uVar4,fVar2);
  fVar2 = (float)dVar1;
  FUN_10019d60();
  fVar2 = (float)(double)CONCAT44(uVar4,fVar2);
  *(float *)(param_1 + 0x124) = (float)dVar1 / fVar2;
  FUN_10019d60();
  fVar2 = (float)(double)CONCAT44(uVar4,fVar2);
  uVar4 = 0x3f000000;
  uVar5 = 0;
  if (0.5 <= fVar2) {
    FUN_10019d60();
    fVar3 = (float)(double)CONCAT44(uVar5,uVar4) / fVar2;
    *(float *)(param_1 + 0x13c) = fVar3;
    FUN_10019d60();
    fVar3 = (float)(double)CONCAT44(uVar5,fVar3) / fVar2;
    *(float *)(param_1 + 0x140) = fVar3;
    FUN_10019d60();
    *(float *)(param_1 + 0x144) = (float)(double)CONCAT44(uVar5,fVar3) / fVar2;
  }
  else {
    *(undefined4 *)(param_1 + 0x140) = 0;
    *(undefined4 *)(param_1 + 0x13c) = 0;
    *(undefined4 *)(param_1 + 0x144) = 0x3f800000;
  }
  *(undefined4 *)(param_1 + 0xa0) = 0;
  *(undefined4 *)(param_1 + 0x9c) = 0;
  *(undefined4 *)(param_1 + 0x98) = 0;
  *(undefined4 *)(param_1 + 0x94) = 0;
  *(undefined4 *)(param_1 + 0x90) = 0;
  *(undefined4 *)(param_1 + 0x8c) = 0;
  *(undefined4 *)(param_1 + 0x88) = 0;
  *(undefined4 *)(param_1 + 0x130) = 0;
  *(undefined4 *)(param_1 + 0x134) = 0;
  *(undefined4 *)(param_1 + 300) = 0;
  return;
}



void __cdecl LocalDiseaseUpdateSecond_Vampire(int param_1,int param_2,int param_3)

{
  float fVar1;
  uint uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  float10 fVar6;
  float fVar7;
  float fVar8;
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  float fVar11;
  float fVar12;
  
                    // 0x7c10  31  LocalDiseaseUpdateSecond_Vampire
  iVar4 = 0;
  fVar12 = 0.0;
  uVar2 = *(uint *)(param_1 + 0x20);
  uVar3 = *(uint *)(param_1 + 0x10);
  iVar5 = *(int *)(param_1 + 0x24) + *(int *)(param_1 + 0x14) +
          (uint)CARRY4(uVar2,*(uint *)(param_1 + 0x10));
  if (*(int *)(param_2 + 0x44) != 0) {
    iVar4 = 0x25;
    fVar7 = *(float *)(param_3 + 0x458) * *(float *)(param_3 + 0x438) + *(float *)(param_3 + 0xf0);
    if (0.0 <= fVar7) {
      fVar12 = fVar7;
    }
    fVar12 = fVar12 * 37.0 + 0.0;
  }
  if (*(int *)(param_2 + 0x48) != 0) {
    iVar4 = iVar4 + 4;
    fVar12 = fVar12 + *(float *)(param_3 + 0xf4) * 4.0;
  }
  if (*(int *)(param_2 + 0x4c) != 0) {
    iVar4 = iVar4 + 3;
    fVar12 = fVar12 + *(float *)(param_3 + 0xf8) * 3.0;
  }
  if (*(int *)(param_2 + 0x50) != 0) {
    iVar4 = iVar4 + 3;
    fVar12 = fVar12 + *(float *)(param_3 + 0xfc) * 3.0;
  }
  if (*(int *)(param_2 + 0x54) != 0) {
    iVar4 = iVar4 + 0xc;
    fVar8 = *(float *)(param_3 + 0x45c) * *(float *)(param_3 + 0x454) + *(float *)(param_3 + 0x100);
    fVar7 = 0.0;
    if (0.0 <= fVar8) {
      fVar7 = fVar8;
    }
    fVar12 = fVar12 + fVar7 * 12.0;
  }
  if (*(int *)(param_2 + 0x58) != 0) {
    iVar4 = iVar4 + 0xc;
    fVar8 = *(float *)(param_3 + 0x450) * *(float *)(param_3 + 0x428) + *(float *)(param_3 + 0x104);
    fVar7 = 0.0;
    if (0.0 <= fVar8) {
      fVar7 = fVar8;
    }
    fVar12 = fVar12 + fVar7 * 12.0;
  }
  if (*(int *)(param_2 + 0x5c) != 0) {
    iVar4 = iVar4 + 3;
    fVar12 = fVar12 + *(float *)(param_3 + 0x108) * 3.0;
  }
  if (*(int *)(param_2 + 0x60) != 0) {
    iVar4 = iVar4 + 3;
    fVar12 = fVar12 + *(float *)(param_3 + 0x10c) * 3.0;
  }
  fVar7 = 1.0;
  if (iVar4 != 0) {
    fVar7 = fVar12 / (float)iVar4;
  }
  fVar12 = *(float *)(param_2 + 0x7c) + *(float *)(param_3 + 0x10);
  *(float *)(param_1 + 0x5c) = fVar12;
  if (*(int *)(param_1 + 200) != 0) {
    fVar8 = *(float *)(param_3 + 0x138);
    if (*(int *)(param_3 + 0xc) != 0) {
      fVar8 = fVar8 + *(float *)(param_3 + 0x13c);
    }
    fVar11 = 0.0;
    if (0.0 <= fVar8) {
      fVar11 = fVar8;
    }
    *(float *)(param_1 + 0x5c) = (fVar11 - *(float *)(param_1 + 0x74) * fVar11 * 3.0) + fVar12;
  }
  fVar7 = *(float *)(param_1 + 0x5c) * fVar7;
  *(float *)(param_1 + 0x5c) = fVar7;
  if (fVar7 < 0.05) {
    if (*(float *)(param_3 + 0x14) <= 0.0) {
      *(undefined4 *)(param_1 + 0x5c) = 0;
    }
    else {
      *(undefined4 *)(param_1 + 0x5c) = 0x3d4ccccd;
    }
  }
  *(float *)(param_1 + 0x60) = *(float *)(param_3 + 0x18) + *(float *)(param_2 + 0x88);
  *(float *)(param_1 + 100) = *(float *)(param_2 + 0x84) + *(float *)(param_3 + 0x20);
  fVar12 = *(float *)(param_3 + 0x11c) + *(float *)(param_2 + 0x80);
  auVar9 = ZEXT416((uint)fVar12);
  *(float *)(param_1 + 0x68) = fVar12;
  FUN_10019d60();
  auVar10._4_12_ = auVar9._4_12_;
  auVar10._0_4_ = (float)auVar9._0_8_;
  auVar9 = auVar10;
  FUN_10019d60();
  *(float *)(param_1 + 0x6c) = auVar10._0_4_ / (float)auVar9._0_8_;
  fVar12 = 0.0;
  if (*(float *)(param_1 + 0x60) <= 0.0 && *(float *)(param_1 + 0x60) != 0.0) {
    *(undefined4 *)(param_1 + 0x60) = 0;
  }
  if (*(float *)(param_1 + 100) <= 0.0 && *(float *)(param_1 + 100) != 0.0) {
    *(undefined4 *)(param_1 + 100) = 0;
  }
  fVar7 = *(float *)(param_1 + 0x60) - *(float *)(param_2 + 0x88);
  if ((-1 < iVar5) && ((0 < iVar5 || (10 < uVar2 + uVar3)))) {
    fVar12 = (fVar7 * fVar7) / 100000.0;
  }
  fVar7 = fVar7 / (fVar7 + 30.0);
  fVar8 = *(float *)(param_1 + 0x74);
  fVar11 = *(float *)(param_1 + 0x70);
  fVar1 = *(float *)(param_1 + 0x78);
  if ((*(byte *)(param_3 + 0x2cc) & 2) != 0) {
    *(undefined4 *)(param_1 + 0x48) = 0;
    return;
  }
  fVar6 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f800000);
  fVar7 = ((float)fVar6 * fVar1 * 100.0 +
          (fVar11 * 3.0) / (fVar11 + 0.3) + fVar8 * fVar8 * 1.7 * fVar7 * fVar7 + fVar12) *
          *(float *)(param_2 + 0x34) * (*(float *)(param_3 + 0x164) + 96.0) +
          *(float *)(param_1 + 0x4c);
  fVar12 = 200.0;
  if (fVar7 <= 200.0) {
    fVar12 = fVar7;
  }
  fVar6 = FUN_1001a2d0((double)fVar12);
  *(float *)(param_1 + 0x48) = (float)fVar6;
  return;
}



void __cdecl LocalDiseaseUpdateThird_Vampire(int param_1,int param_2,int param_3)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  float10 fVar5;
  float fVar6;
  float fVar7;
  double dVar9;
  float fVar10;
  float fVar11;
  ulonglong uVar12;
  undefined4 uVar13;
  undefined1 auVar8 [16];
  
                    // 0x7fc0  32  LocalDiseaseUpdateThird_Vampire
  uVar1 = *(uint *)(param_1 + 0x20) + *(uint *)(param_1 + 0x10);
  iVar3 = *(int *)(param_1 + 0x24) + *(int *)(param_1 + 0x14) +
          (uint)CARRY4(*(uint *)(param_1 + 0x20),*(uint *)(param_1 + 0x10));
  fVar11 = *(float *)(param_1 + 0x54) * *(float *)(param_2 + 0x38) * *(float *)(param_2 + 0x30);
  if (((*(int *)(param_2 + 0x78) == 1) && (0.0 < *(float *)(param_3 + 0x4e0))) &&
     (*(int *)(param_1 + 0x1c8) < 1)) {
    fVar6 = *(float *)(param_1 + 0x1b4) + 1.0;
    *(float *)(param_1 + 0x1b4) = fVar6;
    fVar6 = (float)*(int *)(param_3 + 0x4d4) + fVar6;
    *(float *)(param_1 + 0x1b4) = fVar6;
    dVar9 = (double)*(int *)(param_3 + 0x188) * 0.25;
    if (1.2 <= dVar9) {
      dVar9 = 1.2;
    }
    fVar11 = (fVar6 / 80.0 + 1.0) * *(float *)(param_3 + 0x4e0) * *(float *)(param_3 + 0x4e0) *
             (float)(dVar9 * 1000.0 + (double)fVar11);
  }
  if (0 < *(int *)(param_1 + 0x1c8)) {
    *(float *)(param_1 + 0x1b4) = *(float *)(param_1 + 0x1b4) - 2.0;
  }
  *(float *)(param_1 + 0x50) = fVar11;
  if ((*(float *)(param_1 + 0x48) <= 0.0) || (*(int *)(param_3 + 0x434) < 1)) {
    *(undefined4 *)(param_1 + 0x48) = 0;
  }
  else {
    *(float *)(param_1 + 0x58) = *(float *)(param_1 + 0x58) + 1.0;
  }
  fVar11 = *(float *)(param_1 + 100);
  auVar8 = ZEXT416((uint)fVar11);
  FUN_10019d60();
  fVar6 = (float)auVar8._0_8_;
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  fVar5 = FUN_1001a2d0((double)fVar6);
  *(float *)(param_1 + 0x8c) =
       (float)fVar5 * (float)(fVar4 * (float10)((fVar11 * fVar11 * fVar11) / 500000.0));
  fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
  if (((0.0 < *(float *)(param_3 + 0x20)) && (-1 < iVar3)) && ((0 < iVar3 || (uVar1 != 0)))) {
    *(float *)(param_1 + 0x8c) =
         *(float *)(param_1 + 0x84) * (float)fVar4 + *(float *)(param_1 + 0x8c);
  }
  fVar11 = *(float *)(param_1 + 0x8c) / 1000.0 - *(float *)(param_1 + 0x84);
  if ((*(float *)(param_1 + 0x84) < fVar11) && (*(int *)(param_3 + 0x480) == 0)) {
    *(float *)(param_1 + 0x84) = fVar11;
  }
  iVar2 = iVar3 + (uint)(0xfffffffd < uVar1);
  if ((((iVar2 <= *(int *)(param_2 + 0x2c)) &&
       ((((iVar2 < *(int *)(param_2 + 0x2c) || (uVar1 + 2 < *(uint *)(param_2 + 0x28))) &&
         (*(float *)(param_1 + 0x84) < 1.0)) && ((0.0 < *(float *)(param_3 + 0x20) && (-1 < iVar3)))
        ))) && ((0 < iVar3 || (uVar1 != 0)))) && (*(int *)(param_3 + 0x480) == 0)) {
    *(float *)(param_1 + 0x84) = *(float *)(param_1 + 0x84) + 2.0;
  }
  if (*(float *)(param_1 + 0x8c) < 0.0) {
    *(undefined4 *)(param_1 + 0x8c) = 0;
  }
  if (*(int *)(param_3 + 0x480) != 0) {
    FUN_10019d60();
    uVar12 = FUN_10019a2e();
    *(ulonglong *)(param_3 + 0x470) = uVar12;
  }
  if ((((*(int *)(param_2 + 0x78) == 1) && (-1 < iVar3)) && ((0 < iVar3 || (uVar1 != 0)))) &&
     ((*(int *)(param_1 + 0x1c8) < 1 && (4.0 < *(float *)(param_3 + 0x460))))) {
    if (((*(int *)(param_3 + 0x40c) == 0) &&
        (*(float *)(param_2 + 0xac) < *(float *)(param_1 + 0x74) ||
         *(float *)(param_2 + 0xac) == *(float *)(param_1 + 0x74))) ||
       (*(float *)(param_2 + 0xac) <= 0.0)) {
      *(float *)(param_1 + 0x1b4) = *(float *)(param_1 + 0x1b4) + 1.0;
    }
    else {
      fVar4 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f666666);
      iVar2 = (*DAT_10024228)(1,0x14);
      fVar11 = (float)iVar2 + fVar6 * (float)fVar4;
      fVar4 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f99999a);
      iVar2 = 12000;
      if (*(int *)(param_3 + 0x40c) != 0) {
        iVar2 = 100000;
      }
      fVar7 = (float)iVar2 * (float)fVar4;
      auVar8 = ZEXT416((uint)fVar7);
      fVar4 = (float10)(*DAT_1002422c)(0x3f333333,0x3f99999a);
      FUN_10019d60();
      fVar10 = (float)auVar8._0_8_ * (float)fVar4;
      if (100.0 < fVar7) {
        fVar7 = fVar7 * (*(float *)(param_1 + 0x1b4) / 200.0);
      }
      if (fVar10 <= fVar7) {
        fVar7 = fVar10;
      }
      if (fVar7 <= fVar11) {
        fVar11 = fVar7;
      }
      fVar7 = (*(float *)(param_1 + 0x1c0) * fVar11) / *(float *)(param_1 + 0x1c4);
      fVar11 = fVar6;
      if (fVar7 <= fVar6) {
        fVar11 = fVar7;
      }
      *(float *)(param_1 + 0x8c) = *(float *)(param_1 + 0x8c) + fVar11;
      fVar4 = (float10)(*DAT_1002422c)(0,0x3e4ccccd);
      *(float *)(param_1 + 0x9c) =
           (2.0 - *(float *)(param_1 + 0x1c0) / *(float *)(param_1 + 0x1c4)) * fVar11 * (float)fVar4
           + *(float *)(param_1 + 0x9c);
      if ((*(int *)(param_2 + 0x24) < iVar3) ||
         (((*(int *)(param_2 + 0x24) <= iVar3 && (*(uint *)(param_2 + 0x20) < uVar1)) ||
          (0 < *(int *)(param_3 + 0x40c))))) {
        uVar13 = 0x3f800000;
      }
      else {
        uVar13 = 0x3c23d70a;
      }
      fVar4 = (float10)(*DAT_1002422c)(0,uVar13);
      *(float *)(param_1 + 0x9c) =
           (2.0 - *(float *)(param_1 + 0x1c0) / *(float *)(param_1 + 0x1c4)) * fVar11 * (float)fVar4
           + *(float *)(param_1 + 0x9c);
    }
  }
  if (fVar6 <= *(float *)(param_1 + 0x8c)) {
    *(float *)(param_1 + 0x8c) = fVar6;
  }
  fVar11 = 0.08;
  if (0.08 <= *(float *)(param_2 + 100)) {
    fVar11 = *(float *)(param_2 + 100);
  }
  *(float *)(param_2 + 100) = fVar11;
  if ((*(int *)(param_1 + 0x1c8) < 1) && (1.0 < *(float *)(param_3 + 0x460))) {
    fVar4 = (float10)(*DAT_1002422c)(0,0x3f800000);
    if ((*(int *)(param_1 + 0x1c) < 1) &&
       ((*(int *)(param_1 + 0x1c) < 0 || (*(int *)(param_1 + 0x18) == 0)))) {
      fVar11 = (*(float *)(param_2 + 0x68) - *(float *)(param_2 + 100)) * 10.0 *
               (float)fVar4 * 0.001;
      if (fVar11 <= 0.0001) {
        fVar11 = 0.0001;
      }
      *(float *)(param_2 + 100) = fVar11 + *(float *)(param_2 + 100);
    }
    fVar11 = *(float *)(param_2 + 100) + 0.0007;
    *(float *)(param_2 + 100) = fVar11;
    if (*(int *)(param_2 + 0x44) != 0) {
      *(float *)(param_2 + 100) = fVar11 + 0.0005;
    }
    if (*(int *)(param_2 + 0x78) == 1) {
      fVar11 = *(float *)(param_2 + 100) + 0.0008;
      *(float *)(param_2 + 100) = fVar11;
      if (*(float *)(param_1 + 0x1c4) <= *(float *)(param_1 + 0x1c0)) {
        *(float *)(param_2 + 100) = fVar11 + 0.001;
      }
    }
    if (0.0 < *(float *)(param_1 + 0x1d4)) {
      fVar6 = *(float *)(param_1 + 0x1d4) * 0.0001;
      fVar11 = 0.0015;
      if (fVar6 <= 0.0015) {
        fVar11 = fVar6;
      }
      *(float *)(param_2 + 100) = fVar11 + *(float *)(param_2 + 100);
    }
  }
  fVar11 = *(float *)(param_3 + 0x468) * 0.002 + 1.0;
  if (*(int *)(param_3 + 0x160) == 0) {
    fVar11 = fVar11 - 0.45;
  }
  fVar11 = *(float *)(param_2 + 0x68) * fVar11;
  fVar6 = *(float *)(param_2 + 100);
  if (fVar11 <= *(float *)(param_2 + 100)) {
    fVar6 = fVar11;
  }
  *(float *)(param_2 + 100) = fVar6;
  return;
}



void __cdecl LocalDiseaseUpdateFourth_Vampire(int param_1,int param_2,int param_3)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  float10 fVar6;
  float fVar7;
  float fVar8;
  undefined1 auVar11 [12];
  double dVar9;
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  double dVar10;
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  undefined1 auVar20 [16];
  undefined1 auVar21 [16];
  undefined1 auVar22 [16];
  undefined1 auVar23 [16];
  undefined1 auVar24 [16];
  undefined1 auVar25 [16];
  float fVar26;
  float fVar27;
  float fVar28;
  double dVar29;
  float fVar30;
  undefined4 uVar31;
  float local_44;
  float fStack_3c;
  float fStack_34;
  float local_30;
  float fStack_28;
  float fStack_20;
  float local_1c;
  double dStack_10;
  undefined1 auVar14 [16];
  
                    // 0x8740  29  LocalDiseaseUpdateFourth_Vampire
  fVar7 = *(float *)(param_1 + 0x5c) / 100.0;
  uVar5 = *(uint *)(param_1 + 0x20) + *(uint *)(param_1 + 0x10);
  uVar1 = *(int *)(param_1 + 0x24) + *(int *)(param_1 + 0x14) +
          (uint)CARRY4(*(uint *)(param_1 + 0x20),*(uint *)(param_1 + 0x10));
  auVar17 = ZEXT816(0);
  local_44 = 0.0;
  local_30 = 0.0;
  if ((-1 < *(int *)(param_2 + 0x14)) &&
     ((0 < *(int *)(param_2 + 0x14) || (*(int *)(param_2 + 0x10) != 0)))) {
    FUN_10019d60();
    auVar12._4_12_ = auVar17._4_12_;
    auVar12._0_4_ = (float)auVar17._0_8_ * *(float *)(param_2 + 0x3c);
    auVar17 = auVar12;
    FUN_10019d60();
    local_30 = auVar12._0_4_ / (float)auVar17._0_8_;
    auVar17 = ZEXT416(0);
  }
  auVar12 = auVar17;
  if ((-1 < *(int *)(param_2 + 0x2c)) &&
     ((0 < *(int *)(param_2 + 0x2c) || (*(int *)(param_2 + 0x28) != 0)))) {
    FUN_10019d60();
    auVar13._4_12_ = auVar17._4_12_;
    auVar13._0_4_ = (float)auVar17._0_8_ * *(float *)(param_1 + 0x68);
    auVar17 = auVar13;
    FUN_10019d60();
    auVar12 = ZEXT416((uint)(auVar13._0_4_ / (float)auVar17._0_8_));
    auVar17 = ZEXT416(0);
  }
  if (0.0 <= auVar12._0_4_) {
    auVar17._4_12_ = auVar17._4_12_;
    auVar17._0_4_ = auVar12._0_4_;
  }
  if ((-1 < *(int *)(param_1 + 0x1c)) &&
     ((0 < *(int *)(param_1 + 0x1c) || (*(int *)(param_1 + 0x18) != 0)))) {
    fVar8 = *(float *)(param_1 + 0x1a8) + 1.0;
    auVar12 = ZEXT416((uint)fVar8);
    *(float *)(param_1 + 0x1a8) = fVar8;
    if ((*(int *)(param_2 + 0x24) < 0) ||
       ((*(int *)(param_2 + 0x24) < 1 && (*(int *)(param_2 + 0x20) == 0)))) {
      if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (uVar5 != 0)))) {
        if ((*(int *)(param_3 + 0x404) == 0) && (*(int *)(param_3 + 0x40c) == 0)) {
          iVar2 = (*DAT_10024228)(0,10);
          if (iVar2 < 1) {
            uVar3 = (*DAT_10024228)(0,*(int *)(param_3 + 0x420) + 1);
            fVar6 = (float10)(*DAT_1002422c)(0,0x40400000);
            fVar26 = (*(float *)(param_1 + 0x1a8) / 30.0) * (float)fVar6;
            auVar12 = ZEXT416((uint)fVar26);
            fVar8 = 1.0;
            if (1.0 <= fVar26) {
              fVar8 = fVar26;
            }
            FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c)
                        );
            FUN_10019d60();
            dVar9 = (double)*(float *)(param_1 + 0x1d4) * 0.1;
            *(float *)(param_1 + 0x8c) = fVar8 * (float)auVar12._0_8_ + *(float *)(param_1 + 0x8c);
            dVar10 = dVar9;
            FUN_10019d60();
            dVar10 = (double)((float)dVar10 * *(float *)(param_1 + 0x1a8)) / 90.0;
            if (dVar10 <= dVar9) {
              dVar9 = dVar10;
            }
            if (*(float *)(param_1 + 0x1d4) <= 6.6) {
              dVar10 = 0.008;
            }
            else {
              dVar10 = 0.003;
            }
            dVar10 = (double)*(float *)(param_3 + 0x468) * dVar10;
            dVar29 = dVar10;
            FUN_10019d60();
            local_44 = (float)(dVar10 * dVar29 + (double)(float)(dVar9 + 0.0));
            auVar12 = ZEXT416((uint)local_44);
            if (*(int *)(param_3 + 4) < 5) {
              iVar2 = (*DAT_10024228)(1,1);
              *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
              *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
            }
          }
          iVar2 = (*DAT_10024228)(0,2);
          if (iVar2 < *(int *)(param_3 + 0x420)) {
            uVar3 = (*DAT_10024228)(1,*(int *)(param_3 + 0x420) + 1);
            FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c)
                        );
            FUN_10019d60();
            auVar15._4_12_ = auVar12._4_12_;
            auVar15._0_4_ = (float)auVar12._0_8_ + *(float *)(param_1 + 0x8c);
            *(float *)(param_1 + 0x8c) = auVar15._0_4_;
            goto LAB_10008a64;
          }
        }
        else {
          uVar3 = (*DAT_10024228)(1,*(int *)(param_3 + 0x420) + 1);
          FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c));
          FUN_10019d60();
          auVar16._4_12_ = auVar12._4_12_;
          auVar16._0_4_ = (float)auVar12._0_8_ + *(float *)(param_1 + 0x8c);
          *(float *)(param_1 + 0x8c) = auVar16._0_4_;
          if (*(int *)(param_3 + 4) < 5) {
            iVar2 = (*DAT_10024228)(1,1);
            *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
            *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
          }
          FUN_10019d60();
          local_44 = (float)(auVar16._0_8_ * 0.01 + 0.0);
        }
      }
    }
    else {
      iVar2 = (*DAT_10024228)(0,10);
      if (iVar2 < 1) {
        uVar3 = (*DAT_10024228)(0,*(int *)(param_3 + 0x420) + 1);
        fVar6 = (float10)(*DAT_1002422c)(0,0x40400000);
        fVar8 = (*(float *)(param_1 + 0x1a8) / 30.0) * (float)(int)fVar6;
        auVar11 = ZEXT812(0x3f800000);
        if (1.0 <= fVar8) {
          auVar11._4_8_ = 0;
          auVar11._0_4_ = fVar8;
        }
        auVar14._12_4_ = 0;
        auVar14._0_12_ = auVar11;
        FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c));
        FUN_10019d60();
        dVar9 = (double)*(float *)(param_1 + 0x1d4) * 0.1;
        *(float *)(param_1 + 0x9c) =
             auVar11._0_4_ * (float)auVar14._0_8_ + *(float *)(param_1 + 0x9c);
        dVar10 = dVar9;
        FUN_10019d60();
        dVar10 = (double)((float)dVar10 * *(float *)(param_1 + 0x1a8)) / 90.0;
        if (dVar10 <= dVar9) {
          dVar9 = dVar10;
        }
        if (*(float *)(param_1 + 0x1d4) <= 5.6) {
          dVar10 = 0.008;
        }
        else {
          dVar10 = 0.003;
        }
        dVar10 = (double)(*(float *)(param_3 + 0x468) * 10.0) * dVar10;
        dVar29 = dVar10;
        FUN_10019d60();
        local_44 = (float)(dVar10 * dVar29 + (double)(float)(dVar9 + 0.0));
        auVar12 = ZEXT416((uint)local_44);
        iVar2 = (*DAT_10024228)(1,1);
        if (*(int *)(param_3 + 4) < 5) {
          *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
          *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
        }
      }
      iVar2 = (*DAT_10024228)(0,2);
      if (iVar2 < *(int *)(param_3 + 0x420)) {
        uVar3 = (*DAT_10024228)(1,*(int *)(param_3 + 0x420) + 1);
        FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c));
        FUN_10019d60();
        auVar15._4_12_ = auVar12._4_12_;
        auVar15._0_4_ = (float)auVar12._0_8_ + *(float *)(param_1 + 0x9c);
        *(float *)(param_1 + 0x9c) = auVar15._0_4_;
LAB_10008a64:
        FUN_10019d60();
        local_44 = (float)(auVar15._0_8_ * 0.006 + (double)local_44);
      }
    }
  }
  if (*(int *)(param_2 + 0xe0) == 2) {
    if (*(int *)(param_3 + 0x160) == 0) {
      uVar31 = 1;
    }
    else if (*(int *)(param_3 + 0x160) < 3) {
      uVar31 = 2;
    }
    else {
      uVar31 = 4;
    }
    iVar2 = (*DAT_10024228)(0,uVar31);
    fVar8 = (float)iVar2 + *(float *)(param_2 + 0xf4);
    *(float *)(param_2 + 0xf4) = fVar8;
    fVar8 = (fVar8 * fVar8) / 1000.0;
    *(float *)(param_2 + 0xf8) = fVar8;
    *(float *)(param_1 + 0x50) = fVar8 * 10000.0 + *(float *)(param_1 + 0x50);
  }
  else {
    *(undefined4 *)(param_2 + 0xf4) = 0;
  }
  fStack_20 = 0.0;
  if ((((*(int *)(param_3 + 0x3fc) == 0) && (*(int *)(param_3 + 0x400) == 0)) &&
      (*(int *)(param_3 + 0x404) == 0)) && (*(int *)(param_3 + 0x40c) == 0)) {
    *(undefined4 *)(param_1 + 0x88) = 0;
  }
  else {
    iVar2 = *(int *)(param_3 + 0xe4);
    if (iVar2 != 0) {
      if (((*(int *)(param_1 + 0x1c) < 1) &&
          ((*(int *)(param_1 + 0x1c) < 0 || (*(int *)(param_1 + 0x18) == 0)))) &&
         (*(int *)(param_3 + 0x40c) < 1)) {
        iVar2 = (*DAT_10024228)(0,6);
        *(float *)(param_1 + 0xb8) = (float)iVar2 + *(float *)(param_1 + 0xb8);
        fVar6 = (float10)(*DAT_1002422c)(0,0x3f800000);
        fVar7 = (*(float *)(param_1 + 0xb8) * *(float *)(param_1 + 0xb8)) / 10000.0;
        auVar17 = ZEXT416((uint)fVar7);
        FUN_10019d60();
        dVar9 = auVar17._0_8_;
LAB_10008ef0:
        local_1c = (float)fVar6;
        fVar8 = *(float *)(param_2 + 0x34);
        *(undefined4 *)(param_1 + 0x1a8) = 0;
        *(float *)(param_1 + 0x88) =
             *(float *)(param_1 + 0x88) -
             (fVar7 * (float)dVar9 * fVar8 + *(float *)(param_1 + 0xb8) * local_1c);
        goto LAB_10009663;
      }
      if (iVar2 != 0) {
        if (*(int *)(param_3 + 0x40c) < 1) {
          iVar2 = (*DAT_10024228)(0,4);
          *(float *)(param_1 + 0xb8) = (float)iVar2 + *(float *)(param_1 + 0xb8);
          fVar6 = (float10)(*DAT_1002422c)(0,0x3f800000);
          fVar7 = (*(float *)(param_1 + 0xb8) * *(float *)(param_1 + 0xb8)) / 10000.0;
          auVar17 = ZEXT416((uint)fVar7);
          FUN_10019d60();
          dVar9 = auVar17._0_8_;
          goto LAB_10008ef0;
        }
        if (iVar2 != 0) {
          fVar6 = (float10)(*DAT_1002422c)(0,0x40000000);
          *(float *)(param_1 + 0xb8) = *(float *)(param_1 + 0xb8) + (float)fVar6;
          fVar6 = (float10)(*DAT_1002422c)(0,0x3f800000);
          fVar7 = (*(float *)(param_1 + 0xb8) * *(float *)(param_1 + 0xb8)) / 10000.0;
          auVar17 = ZEXT416((uint)fVar7);
          FUN_10019d60();
          *(float *)(param_1 + 0x88) =
               *(float *)(param_1 + 0x88) -
               (fVar7 * (float)auVar17._0_8_ * *(float *)(param_2 + 0x34) +
               *(float *)(param_1 + 0xb8) * (float)fVar6);
          goto LAB_10009663;
        }
      }
    }
    *(undefined4 *)(param_1 + 0xb8) = 0;
    fVar6 = (float10)(*DAT_1002422c)(0,0x3f800000);
    dVar9 = (double)((float)fVar6 * (auVar17._0_4_ * fVar7 + local_30 * fVar7));
    dVar10 = (1.02 - (double)*(float *)(param_1 + 0x74)) * dVar9;
    FUN_10019d60();
    fStack_20 = (float)(dVar10 * (double)(float)dVar9);
    if ((*(int *)(param_2 + 0x78) == 1) && (*(int *)(param_1 + 0x1c8) < 1)) {
      fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3ecccccd);
      fStack_20 = (float)(fVar6 * (float10)fStack_20);
    }
    iVar2 = *(int *)(param_1 + 0x1c);
    fVar7 = *(float *)(param_1 + 0x88) + fStack_20;
    auVar18 = ZEXT416((uint)fVar7);
    *(float *)(param_1 + 0x88) = fVar7;
    if (iVar2 < 0) {
LAB_100097c0:
      if (0.0 < *(float *)(param_1 + 0x1a8)) {
        *(float *)(param_1 + 0x1a8) = *(float *)(param_1 + 0x1a8) - 1.0;
      }
    }
    else if ((iVar2 < 1) && (*(int *)(param_1 + 0x18) == 0)) {
LAB_100097ad:
      if ((iVar2 < 1) && ((iVar2 < 0 || (*(int *)(param_1 + 0x18) == 0)))) goto LAB_100097c0;
    }
    else {
      uVar3 = (uint)CARRY4(uVar5,*(uint *)(param_2 + 0x20));
      iVar2 = uVar1 + *(int *)(param_2 + 0x24);
      iVar4 = iVar2 + uVar3;
      if ((iVar4 < 0) ||
         ((iVar4 == 0 || SCARRY4(uVar1,*(int *)(param_2 + 0x24)) != SCARRY4(iVar2,uVar3) &&
          (uVar5 + *(uint *)(param_2 + 0x20) == 0)))) {
        iVar2 = *(int *)(param_1 + 0x1c);
        goto LAB_100097ad;
      }
      fStack_3c = 0.0;
      fVar7 = 0.0;
      if (0 < *(int *)(param_3 + 0x434)) {
        if (0 < *(int *)(param_3 + 0x420)) {
          uVar3 = (*DAT_10024228)(0,2);
          fVar6 = (float10)(*DAT_1002422c)(0,0x40400000);
          fVar8 = (*(float *)(param_1 + 0x1a8) / 30.0) * (float)fVar6;
          auVar17 = ZEXT416((uint)fVar8);
          fVar7 = 1.0;
          if (1.0 <= fVar8) {
            fVar7 = fVar8;
          }
          FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c));
          FUN_10019d60();
          auVar18._4_12_ = auVar17._4_12_;
          auVar18._0_4_ = (float)auVar17._0_8_;
          fStack_3c = fVar7 * auVar18._0_4_ + 0.0;
        }
        if (1 < *(int *)(param_3 + 0x420)) {
          fVar6 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
          fVar8 = (*(float *)(param_1 + 0x1a8) * *(float *)(param_1 + 0x1a8)) / 25.0;
          auVar17 = ZEXT416((uint)fVar8);
          fVar7 = 1.0;
          if (fVar8 <= 1.0) {
            fVar7 = fVar8;
          }
          FUN_10018970(*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c),700,0);
          FUN_10019d60();
          fStack_3c = fStack_3c + fVar7 * (float)auVar17._0_8_ * (float)fVar6;
          auVar18 = ZEXT416((uint)fStack_3c);
          iVar2 = (*DAT_10024228)(0,8);
          if ((-1 < *(int *)(param_2 + 0x24)) &&
             (((0 < *(int *)(param_2 + 0x24) || (*(int *)(param_2 + 0x20) != 0)) && (iVar2 < 1)))) {
            iVar2 = (*DAT_10024228)(0,*(undefined4 *)(param_3 + 0x420));
            *(float *)(param_1 + 0x9c) = (float)iVar2 + *(float *)(param_1 + 0x9c);
            local_44 = local_44 + 0.01;
            auVar18 = ZEXT416((uint)local_44);
          }
        }
        if (2 < *(int *)(param_3 + 0x420)) {
          fVar6 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
          fVar8 = (*(float *)(param_1 + 0x1a8) * *(float *)(param_1 + 0x1a8)) / 25.0;
          auVar17 = ZEXT416((uint)fVar8);
          fVar7 = 1.0;
          if (fVar8 <= 1.0) {
            fVar7 = fVar8;
          }
          FUN_10018970(*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c),50000,0);
          FUN_10019d60();
          auVar18._4_12_ = auVar17._4_12_;
          auVar18._0_4_ = (float)auVar17._0_8_ * (float)fVar6;
          fStack_3c = fVar7 * auVar18._0_4_ * *(float *)(param_2 + 0xac) + fStack_3c;
          iVar2 = (*DAT_10024228)(0,8);
          if (((-1 < *(int *)(param_2 + 0x24)) &&
              ((0 < *(int *)(param_2 + 0x24) || (*(int *)(param_2 + 0x20) != 0)))) && (iVar2 < 1)) {
            iVar2 = (*DAT_10024228)(0,*(undefined4 *)(param_3 + 0x420));
            *(float *)(param_1 + 0x9c) = (float)iVar2 + *(float *)(param_1 + 0x9c);
            local_44 = local_44 + 0.04;
            auVar18 = ZEXT416((uint)local_44);
          }
        }
        if (3 < *(int *)(param_3 + 0x420)) {
          fVar6 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
          fVar8 = (*(float *)(param_1 + 0x1a8) * *(float *)(param_1 + 0x1a8)) / 25.0;
          auVar18 = ZEXT416((uint)fVar8);
          fVar7 = 1.0;
          if (fVar8 <= 1.0) {
            fVar7 = fVar8;
          }
          FUN_10018970(*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c),500000,0);
          FUN_10019d60();
          fStack_3c = (float)auVar18._0_8_ * (float)fVar6 * fVar7 * *(float *)(param_2 + 0xac) +
                      fStack_3c;
          if ((-1 < *(int *)(param_2 + 0x24)) &&
             ((0 < *(int *)(param_2 + 0x24) || (*(int *)(param_2 + 0x20) != 0)))) {
            local_44 = local_44 + 0.02;
            auVar18 = ZEXT416((uint)local_44);
          }
        }
        if (4 < *(int *)(param_3 + 0x420)) {
          fVar6 = (float10)(*DAT_1002422c)(0x3f000000,0x3f800000);
          fVar8 = (*(float *)(param_1 + 0x1a8) * *(float *)(param_1 + 0x1a8)) / 25.0;
          auVar18 = ZEXT416((uint)fVar8);
          fVar7 = 1.0;
          if (fVar8 <= 1.0) {
            fVar7 = fVar8;
          }
          FUN_10018970(*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c),5000000,0);
          FUN_10019d60();
          fStack_3c = (float)auVar18._0_8_ * (float)fVar6 * fVar7 * *(float *)(param_2 + 0xac) +
                      fStack_3c;
          if ((-1 < *(int *)(param_2 + 0x24)) &&
             ((0 < *(int *)(param_2 + 0x24) || (*(int *)(param_2 + 0x20) != 0)))) {
            local_44 = local_44 + 0.07;
            auVar18 = ZEXT416((uint)local_44);
          }
        }
        if (1 < *(int *)(param_3 + 0x420)) {
          uVar3 = (*DAT_10024228)(0,2);
          FUN_10018970(uVar3,(int)uVar3 >> 0x1f,*(uint *)(param_1 + 0x18),*(int *)(param_1 + 0x1c));
          FUN_10019d60();
          fVar7 = (float)auVar18._0_8_ + fStack_3c;
          fVar6 = (float10)(*DAT_1002422c)(0x3e800000,0x3ecccccd);
          iVar2 = (*DAT_10024228)(10,0x32);
          auVar17 = ZEXT416((uint)(float)iVar2);
          FUN_10019d60();
          fStack_3c = (float)auVar17._0_8_ * (float)fVar6 + (float)iVar2;
          if (fVar7 <= fStack_3c) {
            fStack_3c = fVar7;
          }
        }
        fVar7 = fStack_3c;
        if (*(int *)(param_2 + 0x78) == 1) {
          iVar2 = (*DAT_10024228)(1,3);
          fVar7 = (float)iVar2 + fStack_3c * 0.02;
        }
      }
      if (0 < *(int *)(param_1 + 0x1c8)) {
        fVar7 = (*(float *)(param_1 + 0x1a8) / 100.0 + 1.75) * fVar7;
      }
      fVar8 = 0.0;
      if (0.0 <= fVar7) {
        fVar8 = fVar7;
      }
      *(float *)(param_1 + 0x88) = fVar8 + *(float *)(param_1 + 0x88);
    }
    fVar7 = *(float *)(param_1 + 0x1a8);
    if (fVar7 <= 0.0) {
      fVar7 = 0.0;
    }
    *(float *)(param_1 + 0x1a8) = fVar7;
    if (1.0 < *(float *)(param_3 + 0x460)) {
      local_44 = local_44 * 2.0;
    }
  }
LAB_10009663:
  auVar25 = ZEXT816(0);
  local_30 = 0.0;
  if (0 < *(int *)(param_1 + 0x1c8)) {
    fVar8 = *(float *)(param_3 + 0x19c) + *(float *)(param_2 + 100);
    fStack_3c = 0.0;
    fStack_28 = 0.0;
    fVar7 = *(float *)(param_1 + 0x1a8);
    auVar17 = ZEXT416((uint)fVar7);
    fVar26 = *(float *)(param_3 + 0x198) + *(float *)(param_1 + 0xd0);
    *(undefined4 *)(param_1 + 500) = 0;
    FUN_10019d60();
    dStack_10 = 1.0;
    fVar27 = (fVar7 + 1400.0) * (float)auVar17._0_8_ * fVar26 * (fVar7 / 90.0);
    dVar10 = ((double)fVar26 + 1.0) - (double)fVar8;
    dVar9 = 10.0;
    if (dVar10 <= 10.0) {
      dVar9 = dVar10;
    }
    if (dVar9 <= 0.2) {
      dVar9 = 0.2;
    }
    dVar29 = ((double)fVar8 + 1.0) - (double)fVar26;
    dVar10 = 5.0;
    if (dVar29 <= 5.0) {
      dVar10 = dVar29;
    }
    if (dVar10 <= 0.2) {
      dVar10 = 0.2;
    }
    iVar2 = *(int *)(param_3 + 0x40c);
    fVar8 = *(float *)(param_2 + 0xac);
    fVar28 = *(float *)(param_1 + 0x74);
    if (iVar2 == 0) {
      fVar30 = fVar8 + fVar28;
    }
    else {
      fVar30 = fVar8 - fVar28;
    }
    fStack_34 = 0.05;
    if (0.05 <= fVar30) {
      if (iVar2 == 0) {
        fStack_34 = fVar8 + fVar28;
      }
      else {
        fStack_34 = fVar8 - fVar28;
      }
    }
    auVar19._0_12_ = ZEXT812(0x3f800000);
    auVar19._12_4_ = 0;
    fVar8 = auVar19._0_4_;
    if (iVar2 == 0) {
      fVar28 = 1.0;
    }
    else {
      fVar28 = fVar28 + fVar8;
    }
    FUN_10019d60();
    *(float *)(param_2 + 100) = (float)((double)*(float *)(param_2 + 100) - auVar19._0_8_ * 0.004);
    if ((*(int *)(param_2 + 0xe0) == 1) || (*(int *)(param_2 + 0xe0) == 2)) {
      if (*(float *)(param_3 + 0x460) <= 2.0) {
        fVar7 = *(float *)(param_1 + 0x1d4);
        if (fVar7 <= 5.0) {
          fVar7 = fVar7 + 3.5;
        }
        else {
          fVar7 = (float)*(int *)(param_3 + 0x160) + 3.5 + fVar7;
        }
      }
      else {
        fVar7 = (float)(*(int *)(param_3 + 0x160) + 7) + *(float *)(param_1 + 0x1d4);
      }
      *(float *)(param_1 + 0x1d4) = fVar7;
      *(float *)(param_3 + 0x490) = *(float *)(param_3 + 0x490) + 1.0;
      *(undefined4 *)(param_1 + 0x1c8) = 0;
      fVar6 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f666666);
      iVar2 = (*DAT_10024228)(0x32,0x96);
      auVar23 = ZEXT816(0);
      fStack_28 = (float)iVar2 + (float)(fVar6 * (float10)fVar27);
      if (((*(int *)(param_3 + 0x40c) == 0) && (-1 < (int)uVar1)) &&
         ((0 < (int)uVar1 || (uVar5 != 0)))) {
        FUN_10019960(uVar5,uVar1,*(uint *)(param_2 + 0x20) + uVar5,
                     *(int *)(param_2 + 0x24) + uVar1 +
                     (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5));
        FUN_10019d60();
        auVar23._0_4_ = (float)auVar23._0_8_;
      }
      local_30 = auVar23._0_4_ * fStack_28;
      fStack_28 = (1.0 - auVar23._0_4_) * fStack_28;
      iVar2 = (*DAT_10024228)(0,100);
      if (iVar2 < 1) {
        iVar4 = 10;
      }
      else {
        iVar2 = (*DAT_10024228)(0,8);
        iVar4 = 0;
        if (iVar2 < 1) {
          iVar4 = 2;
        }
      }
      *(float *)(param_1 + 500) = (float)iVar4;
      if (0.0 < (float)iVar4) {
        fVar6 = (float10)(*DAT_1002422c)(0x3f666666,0x3f8ccccd);
        *(float *)(param_1 + 500) = *(float *)(param_1 + 500) * (float)fVar6;
      }
      if ((*(int *)(param_2 + 0xe0) == 1) && (*(int *)(param_3 + 0x160) < 1)) {
        if (*(float *)(param_3 + 0x460) <= 2.0) {
          dVar9 = 0.67;
        }
        else {
          dVar9 = 0.77;
        }
      }
      else {
        fVar7 = *(float *)(param_3 + 0x460);
        if (*(int *)(param_3 + 0x160) < 2) {
          if (fVar7 <= 2.0) {
            dVar9 = 0.75;
          }
          else {
            dVar9 = 0.85;
          }
        }
        else if (*(int *)(param_3 + 0x160) < 3) {
          if (fVar7 <= 2.0) {
            dVar9 = 0.87;
          }
          else {
            dVar9 = 0.92;
          }
        }
        else {
          if (fVar7 <= 2.0) {
            dVar9 = 0.0;
          }
          else {
            dVar9 = 0.05;
          }
          dVar9 = dVar9 + 0.9;
        }
      }
      fVar7 = (float)(dVar9 * (double)*(float *)(param_3 + 0x3c));
      auVar20 = ZEXT416((uint)fVar7);
      *(float *)(param_3 + 0x3c) = fVar7;
      iVar2 = (*DAT_10024228)(1,3);
      if (*(int *)(param_3 + 0x160) < 1) {
        iVar2 = iVar2 + 2;
      }
      if (0 < *(int *)(param_3 + 0x49c)) {
        iVar2 = iVar2 + 1;
      }
      *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
      *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
      *(undefined4 *)(param_2 + 0xe0) = 3;
    }
    else if (*(int *)(param_2 + 0x78) == 1) {
      fVar6 = (float10)(*DAT_1002422c)(0x3f4ccccd,0x3f99999a);
      fStack_3c = (float)(fVar6 * (float10)((fVar7 / 80.0 + fVar8) * (float)auVar17._0_8_ *
                                            (float)dVar9 * fVar28 * fVar26));
      iVar2 = (*DAT_10024228)(0,2000);
      if (iVar2 < 1) {
        fStack_3c = fStack_3c + 3.0;
      }
      iVar2 = (*DAT_10024228)(0,3000);
      if (iVar2 < 1) {
        fStack_3c = fStack_3c * 3.0;
      }
      iVar2 = (*DAT_10024228)(0,3000);
      if (iVar2 < 1) {
        fStack_3c = fStack_3c + 10.0;
      }
      iVar2 = (*DAT_10024228)(0,4000);
      if (iVar2 < 1) {
        fStack_3c = fStack_3c * 10.0;
      }
      local_44 = local_44 + 0.7;
      fVar6 = (float10)(*DAT_1002422c)(0x3f000000,0x3fc00000);
      fVar7 = 0.2;
      if (0.2 <= (*(float *)(param_1 + 0x1c0) / *(float *)(param_1 + 0x1c4)) * (float)fVar6 *
                 fStack_34) {
        fVar6 = (float10)(*DAT_1002422c)(0x3f000000,0x3fc00000);
        fVar7 = (*(float *)(param_1 + 0x1c0) / *(float *)(param_1 + 0x1c4)) * (float)fVar6 *
                fStack_34;
      }
      fVar7 = (*(float *)(param_3 + 0x4dc) + 5.0) * (float)dVar10 * fVar7;
      *(float *)(param_1 + 500) = fVar7;
      if (*(int *)(param_3 + 0x160) < 1) {
        fVar7 = fVar7 * 0.8;
LAB_10009a5a:
        *(float *)(param_1 + 500) = fVar7;
      }
      else if (*(int *)(param_3 + 0x160) < 2) {
        fVar7 = fVar7 * 0.9;
        goto LAB_10009a5a;
      }
      if (*(int *)(param_3 + 0x40c) == 0) {
        dVar9 = 0.0;
        local_1c = 0.0;
        if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (uVar5 != 0)))) {
          FUN_10019960(uVar5,uVar1,*(uint *)(param_2 + 0x20) + uVar5,
                       *(int *)(param_2 + 0x24) + uVar1 +
                       (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5));
          FUN_10019d60();
          local_1c = (float)dVar9;
        }
        fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x40200000);
        fVar7 = (1.0 - local_1c) * (float)(fVar6 * (float10)fVar27) + *(float *)(param_1 + 0x9c);
        auVar20 = ZEXT416((uint)fVar7);
        *(float *)(param_1 + 0x8c) =
             local_1c * (float)(fVar6 * (float10)fVar27) + *(float *)(param_1 + 0x8c);
        *(float *)(param_1 + 0x9c) = fVar7;
      }
      else {
        fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x40200000);
        fVar7 = (float)fVar6 * fVar27 + *(float *)(param_1 + 0x9c);
        auVar20 = ZEXT416((uint)fVar7);
        *(float *)(param_1 + 0x9c) = fVar7;
      }
    }
    else if ((*(int *)(param_3 + 0x40c) == 0) ||
            (*(float *)(param_3 + 0x460) <= 1.5 && *(float *)(param_3 + 0x460) != 1.5)) {
      fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3f800000);
      iVar2 = 1;
      if (0 < *(int *)(param_3 + 0x4a4)) {
        iVar2 = 10;
      }
      auVar22 = ZEXT816(0);
      fVar27 = (float)iVar2 * (float)fVar6 * fVar27;
      if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (uVar5 != 0)))) {
        FUN_10019960(uVar5,uVar1,*(uint *)(param_2 + 0x20) + uVar5,
                     *(int *)(param_2 + 0x24) + uVar1 +
                     (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5));
        FUN_10019d60();
        auVar22._0_4_ = (float)auVar22._0_8_;
      }
      local_30 = auVar22._0_4_ * fVar27;
      fStack_28 = (1.0 - auVar22._0_4_) * fVar27;
      local_44 = *(float *)(param_1 + 0x1a8) * 0.001 + 0.13 + local_44;
      auVar20 = ZEXT416((uint)local_44);
      iVar2 = (*DAT_10024228)(0,3);
      if (iVar2 < 1) {
        iVar2 = (*DAT_10024228)(1,(uint)(*(int *)(param_3 + 0x42c) == 0) * 2 + 1 +
                                  *(int *)(param_3 + 0x4a8));
        *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
        *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
      }
    }
    else if (0.0 < *(float *)(param_2 + 0xac)) {
      iVar2 = (*DAT_10024228)(0,6);
      if (iVar2 < 1) {
        iVar2 = (*DAT_10024228)(1,(uint)(*(int *)(param_3 + 0x42c) == 0) * 2 + 1 +
                                  *(int *)(param_3 + 0x4a8));
        *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
        *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
      }
      local_44 = *(float *)(param_1 + 0x1a8) * 0.001 + 0.16 + local_44;
      fVar6 = (float10)(*DAT_1002422c)(0x3f400000,0x3fb33333);
      *(float *)(param_1 + 500) = (float)fVar6 * (float)dVar10 * fStack_34 * fStack_34;
      if (0 < *(int *)(param_3 + 0x4a4)) {
        dStack_10 = (double)*(float *)(param_1 + 0x1a8) * 0.1 + 10.0;
      }
      fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x40200000);
      auVar21 = ZEXT816(0);
      fStack_28 = (float)((double)fVar6 * dStack_10 * (double)fVar27);
      if (((*(int *)(param_3 + 0x40c) == 0) && (-1 < (int)uVar1)) &&
         ((0 < (int)uVar1 || (uVar5 != 0)))) {
        FUN_10019960(uVar5,uVar1,*(uint *)(param_2 + 0x20) + uVar5,
                     *(int *)(param_2 + 0x24) + uVar1 +
                     (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5));
        FUN_10019d60();
        auVar21._0_4_ = (float)auVar21._0_8_;
      }
      auVar20._4_12_ = auVar21._4_12_;
      auVar20._0_4_ = auVar21._0_4_ * fStack_28;
      fStack_28 = (1.0 - auVar21._0_4_) * fStack_28;
      local_30 = auVar20._0_4_;
    }
    else {
      fVar6 = (float10)(*DAT_1002422c)(0x3e99999a,0x3fe66666);
      local_30 = (*(float *)(param_3 + 0x4ec) * 40.0 + 1.0) * fVar27 * (float)fVar6;
      local_44 = *(float *)(param_1 + 0x1a8) * 0.001 + 0.05 + local_44;
      auVar20 = ZEXT416((uint)local_44);
      iVar2 = (*DAT_10024228)(0,5);
      if (iVar2 < 1) {
        iVar2 = (*DAT_10024228)(1,(uint)(*(int *)(param_3 + 0x42c) == 0) * 2 + 1 +
                                  *(int *)(param_3 + 0x4a8));
        *(int *)(param_3 + 4) = *(int *)(param_3 + 4) + iVar2;
        *(int *)(param_3 + 0x1c4) = *(int *)(param_3 + 0x1c4) + iVar2;
      }
    }
    FUN_10019d60();
    auVar24._4_12_ = auVar20._4_12_;
    fVar7 = (float)auVar20._0_8_;
    if (fStack_28 <= (float)auVar20._0_8_) {
      fVar7 = fStack_28;
    }
    auVar24._0_4_ = fVar7;
    FUN_10019d60();
    fStack_20 = (float)auVar24._0_8_ + fStack_20;
    fVar8 = 0.0;
    if (0.0 <= fStack_3c) {
      fVar8 = fStack_3c;
    }
    if (local_30 <= fStack_20) {
      fStack_20 = local_30;
    }
    *(float *)(param_1 + 0x104) = fStack_20 + *(float *)(param_1 + 0x104);
    *(float *)(param_1 + 0x1f8) = *(float *)(param_1 + 0x1f8) + fVar7;
    fVar8 = *(float *)(param_1 + 0x1c0) - fVar8;
    auVar25 = ZEXT416((uint)fVar8);
    *(float *)(param_1 + 0x1c0) = fVar8;
  }
  if ((-1 < *(int *)(param_1 + 0x1c)) &&
     (((0 < *(int *)(param_1 + 0x1c) || (*(int *)(param_1 + 0x18) != 0)) &&
      (auVar25 = ZEXT416((uint)*(float *)(param_3 + 0x460)), 1.0 < *(float *)(param_3 + 0x460))))) {
    uVar3 = (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5);
    iVar2 = *(int *)(param_2 + 0x24) + uVar1;
    iVar4 = iVar2 + uVar3;
    if ((-1 < iVar4) &&
       ((iVar4 != 0 && SCARRY4(*(int *)(param_2 + 0x24),uVar1) == SCARRY4(iVar2,uVar3) ||
        (100 < *(uint *)(param_2 + 0x20) + uVar5)))) {
      iVar2 = 0x1e;
      auVar25 = ZEXT416((uint)*(float *)(param_1 + 0x1a8));
      if (*(int *)(param_1 + 0x1ac) == 1) {
        iVar2 = 0x78;
      }
      if (((((float)iVar2 < *(float *)(param_1 + 0x1a8)) && (*(int *)(param_2 + 0x78) != 1)) &&
          (auVar25._0_8_ = (double)*(float *)(param_2 + 100), auVar25._8_8_ = 0,
          0.02 < auVar25._0_8_)) &&
         ((*(int *)(param_3 + 0x40c) < 1 ||
          (((0 < *(int *)(param_3 + 0x40c) && (-1 < *(int *)(param_2 + 0x24))) &&
           ((0 < *(int *)(param_2 + 0x24) || (100 < *(uint *)(param_2 + 0x20))))))))) {
        iVar2 = (*DAT_10024228)(0,1000);
        fVar7 = *(float *)(param_1 + 0x1a8) + 1.0 + *(float *)(param_1 + 0x1d4);
        auVar25 = ZEXT416((uint)fVar7);
        if ((float)iVar2 < fVar7) {
          FUN_10019d60();
          *(float *)(param_2 + 100) =
               (float)((double)*(float *)(param_2 + 100) - auVar25._0_8_ * 0.001);
          fVar7 = *(float *)(param_1 + 0x1a4) + 1.0;
          auVar25 = ZEXT416((uint)fVar7);
          *(float *)(param_1 + 0x1a4) = fVar7;
          if ((-1 < *(int *)(param_2 + 0x24)) &&
             ((0 < *(int *)(param_2 + 0x24) || (0x82 < *(uint *)(param_2 + 0x20))))) {
            iVar2 = (*DAT_10024228)(1,100);
            fVar7 = (float)iVar2 + *(float *)(param_1 + 0x9c);
            auVar25 = ZEXT416((uint)fVar7);
            *(float *)(param_1 + 0x9c) = fVar7;
          }
          if ((-1 < (int)uVar1) && ((0 < (int)uVar1 || (100 < uVar5)))) {
            iVar2 = (*DAT_10024228)(1,0x50);
            fVar7 = (float)iVar2 + *(float *)(param_1 + 0x8c);
            auVar25 = ZEXT416((uint)fVar7);
            *(float *)(param_1 + 0x8c) = fVar7;
          }
          *(undefined4 *)(param_1 + 0x1fc) = 1;
        }
      }
    }
  }
  if (((0 < *(int *)(param_3 + 0x40c)) && (-1 < *(int *)(param_2 + 0x24))) &&
     ((((0 < *(int *)(param_2 + 0x24) || (*(int *)(param_2 + 0x20) != 0)) && (-1 < (int)uVar1)) &&
      ((0 < (int)uVar1 || (200 < uVar5)))))) {
    fVar6 = (float10)(*DAT_1002422c)(0,0x3c23d70a);
    FUN_10019d60();
    iVar2 = (*DAT_10024228)(1,0x14);
    local_30 = (float)fVar6 * (float)auVar25._0_8_;
    auVar17 = ZEXT416((uint)local_30);
    local_30 = (float)iVar2 + local_30;
    fVar6 = (float10)(*DAT_1002422c)(0,0x3d8f5c29);
    iVar2 = (*DAT_10024228)(1,0x14);
    FUN_10019d60();
    auVar12 = ZEXT416((uint)(float)iVar2);
    fVar8 = (float)auVar17._0_8_ * (float)fVar6 + (float)iVar2;
    fVar6 = (float10)(*DAT_1002422c)(0,0x3ca3d70a);
    iVar2 = (*DAT_10024228)(5,0x28);
    FUN_10019d60();
    fVar7 = (float)auVar12._0_8_ * (float)fVar6 + (float)iVar2;
    fVar6 = (float10)(*DAT_1002422c)(0,0x3e19999a);
    iVar2 = (*DAT_10024228)(5,0x28);
    if (fVar8 <= local_30) {
      local_30 = fVar8;
    }
    fVar26 = (float)iVar2 + (float)fVar6 * (float)auVar25._0_8_;
    fVar8 = *(float *)(param_2 + 0x30);
    if (fVar8 <= 0.01) {
      fVar8 = 0.01;
    }
    local_30 = local_30 * fVar8;
    if (fVar26 <= fVar7) {
      fVar7 = fVar26;
    }
    if (*(int *)(param_3 + 0xe4) != 0) {
      local_30 = local_30 * 0.1;
      fVar7 = fVar7 * 0.2;
    }
    if (*(float *)(param_3 + 0x460) <= 1.0 && *(float *)(param_3 + 0x460) != 1.0) {
      local_30 = local_30 * 0.05;
      fVar7 = fVar7 * 0.1;
    }
    if (*(int *)(param_2 + 0x78) == 1) {
      dVar9 = (double)fVar7 * 0.5;
      fVar7 = (float)dVar9;
      FUN_10019960(uVar5,uVar1,uVar5 + *(uint *)(param_2 + 0x20),
                   uVar1 + *(int *)(param_2 + 0x24) + (uint)CARRY4(uVar5,*(uint *)(param_2 + 0x20)))
      ;
      FUN_10019d60();
      *(float *)(param_1 + 0x1c0) = *(float *)(param_1 + 0x1c0) - (float)dVar9;
    }
    *(float *)(param_1 + 0x8c) = local_30 + *(float *)(param_1 + 0x8c);
    *(float *)(param_1 + 0x9c) = fVar7 * 0.85 + *(float *)(param_1 + 0x9c);
    *(float *)(param_1 + 0x88) = fVar7 * 0.15 + *(float *)(param_1 + 0x88);
  }
  if ((*(int *)(param_1 + 0x1c) < 1) &&
     (((*(int *)(param_1 + 0x1c) < 0 || (*(int *)(param_1 + 0x18) == 0)) &&
      (*(int *)(param_2 + 0x78) == 1)))) {
    fVar7 = *(float *)(param_1 + 0x1c4);
    auVar17 = ZEXT416((uint)fVar7);
    if ((*(float *)(param_1 + 0x1c0) <= fVar7 && fVar7 != *(float *)(param_1 + 0x1c0)) &&
       ((*(int *)(param_3 + 0x40c) < 1 ||
        (FUN_10019d60(), (float)auVar17._0_8_ < *(float *)(param_2 + 0xac))))) {
      fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3f800000);
      if ((*(float *)(param_1 + 0x1c4) - *(float *)(param_1 + 0x1c0)) * (float)fVar6 * 0.01 <= 0.2)
      {
LAB_1000a7f4:
        fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3f800000);
        fVar7 = *(float *)(param_1 + 0x1c4);
        if ((fVar7 - *(float *)(param_1 + 0x1c0)) * (float)fVar6 * 0.01 <= 0.2) {
          fVar8 = 0.2;
        }
        else {
          fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3f800000);
          fVar7 = *(float *)(param_1 + 0x1c4);
          fVar8 = (fVar7 - *(float *)(param_1 + 0x1c0)) * (float)fVar6 * 0.01;
        }
      }
      else {
        fVar6 = (float10)(*DAT_1002422c)(0x3c23d70a,0x3f800000);
        fVar7 = *(float *)(param_1 + 0x1c4);
        fVar8 = 2.0;
        if ((fVar7 - *(float *)(param_1 + 0x1c0)) * (float)fVar6 * 0.01 <= 2.0) goto LAB_1000a7f4;
      }
      fVar8 = *(float *)(param_1 + 0x1c0) + fVar8;
      *(float *)(param_1 + 0x1c0) = fVar8;
      if (*(int *)(param_3 + 0xec) < 1) {
        *(float *)(param_1 + 0x1c0) = (float)*(int *)(param_3 + 0x160) + fVar8;
      }
      fVar8 = *(float *)(param_1 + 0x1c0);
      if (fVar7 <= *(float *)(param_1 + 0x1c0)) {
        fVar8 = fVar7;
      }
      *(float *)(param_1 + 0x1c0) = fVar8;
    }
  }
  iVar2 = *(int *)(param_1 + 0x18);
  if ((-1 < *(int *)(param_1 + 0x1c)) && ((0 < *(int *)(param_1 + 0x1c) || (iVar2 != 0)))) {
    iVar2 = *(int *)(param_2 + 0x24) + uVar1 + (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5);
    if ((0 < iVar2) || ((-1 < iVar2 && (*(uint *)(param_2 + 0x20) + uVar5 != 0))))
    goto LAB_1000a99f;
    iVar2 = *(int *)(param_1 + 0x18);
  }
  if (*(int *)(param_1 + 0x1c8) < 1) goto LAB_1000a99f;
  if ((*(int *)(param_1 + 0x1c) < 0) || ((*(int *)(param_1 + 0x1c) < 1 && (iVar2 == 0)))) {
LAB_1000a95d:
    if ((*(int *)(param_2 + 0x78) == 1) && (0.0 < *(float *)(param_3 + 0x4e0))) {
      *(float *)(param_3 + 0x4e0) = *(float *)(param_3 + 0x4e0) + 0.2;
      *(undefined4 *)(param_1 + 0x1e8) = 1;
    }
  }
  else {
    uVar3 = (uint)CARRY4(*(uint *)(param_2 + 0x20),uVar5);
    iVar2 = *(int *)(param_2 + 0x24) + uVar1;
    iVar4 = iVar2 + uVar3;
    if ((-1 < iVar4) &&
       ((iVar4 != 0 && SCARRY4(*(int *)(param_2 + 0x24),uVar1) == SCARRY4(iVar2,uVar3) ||
        (*(uint *)(param_2 + 0x20) + uVar5 != 0)))) goto LAB_1000a95d;
  }
  *(undefined4 *)(param_1 + 0x1c8) = 0;
LAB_1000a99f:
  if (*(float *)(param_1 + 0x1d4) < 300.0) {
    if ((0 < *(int *)(param_3 + 0x4c8)) && (*(int *)(param_1 + 0x1ac) == 1)) {
      local_44 = local_44 * 0.8;
    }
    if (((int)uVar1 < 1) &&
       (((((int)uVar1 < 0 || (uVar5 < 10)) &&
         (*(float *)(param_3 + 0x20) <= 10.0 && *(float *)(param_3 + 0x20) != 10.0)) &&
        (fVar7 = *(float *)(param_2 + 0xa0) * 30.0, *(float *)(param_1 + 0x1d4) < fVar7)))) {
      *(float *)(param_1 + 0x1d4) = fVar7;
    }
    if (((*(int *)(param_3 + 0x42c) == 0) &&
        (*(float *)(param_3 + 0x460) <= 1.0 && *(float *)(param_3 + 0x460) != 1.0)) &&
       (*(int *)(param_1 + 0x1c8) < 1)) {
      if (0.0 < local_44) {
        *(float *)(param_1 + 0x1d4) = *(float *)(param_1 + 0x1d4) + 0.02;
      }
      *(float *)(param_1 + 0x1d4) =
           local_44 * 1.65 * *(float *)(param_2 + 0x34) + *(float *)(param_1 + 0x1d4);
      return;
    }
    *(float *)(param_1 + 0x1d4) =
         *(float *)(param_2 + 0x34) * local_44 + *(float *)(param_1 + 0x1d4);
  }
  return;
}



undefined4 __cdecl
AirTransfer_Vampire(int param_1,undefined4 param_2,undefined4 param_3,int param_4)

{
  float fVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  
                    // 0xaad0  3  AirTransfer_Vampire
  fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
  iVar2 = (*DAT_10024228)(0,100);
  iVar3 = (*DAT_10024228)(0,100);
  if (1.0 <= (float)iVar2) {
    iVar2 = 1;
    if ((float)iVar3 < 1.0) {
      iVar2 = 100;
    }
  }
  else {
    iVar2 = 5000;
  }
  auVar5 = ZEXT416((uint)*(float *)(param_1 + 0x14));
  if (0.0 < *(float *)(param_1 + 0x14)) {
    FUN_10019d60();
    auVar6._4_12_ = auVar5._4_12_;
    auVar6._0_4_ = (float)auVar5._0_8_;
    auVar5 = auVar6;
    FUN_10019d60();
    fVar1 = 12.0 - *(float *)(param_4 + 0x5c) / 10.0;
    if (fVar1 <= 1.0) {
      fVar1 = 1.0;
    }
    if (fVar1 <= (auVar6._0_4_ / (float)auVar5._0_8_) * 100.0 * *(float *)(param_1 + 0x48) *
                 *(float *)(param_1 + 0x118) * (float)fVar4 * (float)iVar2) {
      return 1;
    }
  }
  return 0;
}



undefined4 __cdecl
SeaTransfer_Vampire(int param_1,undefined4 param_2,undefined4 param_3,int param_4)

{
  float fVar1;
  int iVar2;
  int iVar3;
  float10 fVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  
                    // 0xac00  38  SeaTransfer_Vampire
  fVar4 = (float10)(*DAT_1002422c)(0x3dcccccd,0x3f800000);
  iVar2 = (*DAT_10024228)(0,100);
  iVar3 = (*DAT_10024228)(0,100);
  if (iVar2 < 1) {
    iVar2 = 5000;
  }
  else {
    iVar2 = 1;
    if (iVar3 < 1) {
      iVar2 = 100;
    }
  }
  auVar5 = ZEXT416((uint)*(float *)(param_1 + 0x14));
  if (0.0 < *(float *)(param_1 + 0x14)) {
    FUN_10019d60();
    auVar6._4_12_ = auVar5._4_12_;
    auVar6._0_4_ = (float)auVar5._0_8_;
    auVar5 = auVar6;
    FUN_10019d60();
    fVar1 = 10.0 - *(float *)(param_4 + 0x5c) / 10.0;
    if (fVar1 <= 1.0) {
      fVar1 = 1.0;
    }
    if (fVar1 <= (auVar6._0_4_ / (float)auVar5._0_8_) * 100.0 * *(float *)(param_1 + 0x4c) *
                 *(float *)(param_1 + 0x114) * (float)fVar4 * (float)iVar2) {
      return 1;
    }
  }
  return 0;
}



undefined4 __cdecl
LandTransfer_Vampire
          (int param_1,int param_2,undefined4 param_3,float param_4,undefined4 param_5,int param_6)

{
  int iVar1;
  int iVar2;
  float10 fVar3;
  float fVar4;
  undefined1 auVar6 [16];
  undefined1 auVar5 [16];
  
                    // 0xad10  23  LandTransfer_Vampire
  fVar4 = *(float *)(param_2 + 0xbc) * *(float *)((int)param_4 + 0xbc);
  auVar5 = ZEXT416((uint)fVar4);
  fVar3 = (float10)(*DAT_1002422c)(0,0x40000000);
  iVar1 = (*DAT_10024228)(0,100);
  FUN_10019d60();
  auVar6._4_12_ = auVar5._4_12_;
  auVar6._0_4_ = (float)auVar5._0_8_ * 100.0;
  auVar5 = auVar6;
  FUN_10019d60();
  iVar2 = 1;
  if (iVar1 < 1) {
    iVar2 = 1000;
  }
  param_4 = (auVar6._0_4_ / (float)auVar5._0_8_) * *(float *)(param_1 + 0x50) *
            *(float *)(param_1 + 0x110) * fVar4 * (float)fVar3 * (float)iVar2;
  if (((fVar4 < 1.0) && (0x2b - *(int *)(param_1 + 0x160) < *(int *)(param_1 + 0x29c))) &&
     (*(float *)(param_1 + 0x460) <= 2.0 && *(float *)(param_1 + 0x460) != 2.0)) {
    param_4 = param_4 * 0.1;
  }
  iVar1 = (*DAT_10024228)(0,100);
  if (0.0 < *(float *)(param_1 + 0x14)) {
    fVar4 = 13.0 - *(float *)(param_2 + 0x5c);
    if (fVar4 <= 1.0) {
      fVar4 = 1.0;
    }
    if ((fVar4 <= param_4) && (iVar1 < param_6)) {
      return 1;
    }
  }
  return 0;
}



void __fastcall FUN_1000ae71(int param_1)

{
  if (param_1 == DAT_10023004) {
    return;
  }
  FUN_1000b201();
  return;
}



void FUN_1000ae82(uint param_1)

{
  FUN_1000b2fc(param_1);
  return;
}



uint FUN_1000ae8b(undefined4 param_1,int param_2)

{
  byte bVar1;
  uint uVar2;
  
  if (param_2 == 0) {
    uVar2 = FUN_1000aff3();
  }
  else if (param_2 == 1) {
    uVar2 = FUN_1000aede();
  }
  else {
    if (param_2 == 2) {
      bVar1 = FUN_1000b3fe();
    }
    else {
      if (param_2 != 3) {
        return 1;
      }
      bVar1 = FUN_1000b41d();
    }
    uVar2 = (uint)bVar1;
  }
  return uVar2;
}



void FUN_1000aede(void)

{
  code *pcVar1;
  bool bVar2;
  bool bVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  int *piVar7;
  int unaff_EBP;
  undefined4 uVar8;
  undefined4 uVar9;
  
  FUN_1000b8e0(&DAT_10021c90,0x10);
  uVar5 = FUN_1000b48d(0);
  if ((char)uVar5 != '\0') {
    uVar5 = FUN_1000b390();
    *(char *)(unaff_EBP + -0x1d) = (char)uVar5;
    bVar2 = true;
    *(undefined1 *)(unaff_EBP + -0x19) = 1;
    *(undefined4 *)(unaff_EBP + -4) = 0;
    if (DAT_10023b3c != 0) {
      FUN_1000b75c();
    }
    DAT_10023b3c = 1;
    bVar3 = FUN_1000b3f0();
    if (bVar3) {
      FUN_1000b87f();
      FUN_1000b66a(0x1000b8aa);
      FUN_1000b71b();
      FUN_1000b66a(0x1000b727);
      FUN_1000b739();
      iVar6 = FUN_1000ddc8((undefined4 *)&DAT_1001b11c,(undefined4 *)&DAT_1001b12c);
      if ((iVar6 == 0) && (uVar5 = FUN_1000b3c5(), (char)uVar5 != '\0')) {
        FUN_1000dd6c((undefined4 *)&DAT_1001b114,(undefined4 *)&DAT_1001b118);
        DAT_10023b3c = 2;
        bVar2 = false;
        *(undefined1 *)(unaff_EBP + -0x19) = 0;
      }
    }
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
    FUN_1000afe6();
    if (!bVar2) {
      piVar7 = (int *)FUN_1000b756();
      if ((*piVar7 != 0) && (cVar4 = FUN_1000b55d(), cVar4 != '\0')) {
        uVar5 = *(undefined4 *)(unaff_EBP + 0xc);
        uVar9 = 2;
        uVar8 = *(undefined4 *)(unaff_EBP + 8);
        pcVar1 = (code *)*piVar7;
        _guard_check_icall();
        (*pcVar1)(uVar8,uVar9,uVar5);
      }
      DAT_10023818 = DAT_10023818 + 1;
    }
  }
  FUN_1000b926();
  return;
}



void FUN_1000afe6(void)

{
  int unaff_EBP;
  
  FUN_1000b5ea((char)*(undefined4 *)(unaff_EBP + -0x1d));
  return;
}



void FUN_1000aff3(void)

{
  undefined4 uVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021cb0,0xc);
  if (0 < DAT_10023818) {
    DAT_10023818 = DAT_10023818 + -1;
    uVar1 = FUN_1000b390();
    *(char *)(unaff_EBP + -0x1c) = (char)uVar1;
    *(undefined4 *)(unaff_EBP + -4) = 0;
    if (DAT_10023b3c != 2) {
      FUN_1000b75c();
    }
    FUN_1000b45d();
    DAT_10023b3c = 0;
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
    FUN_1000b061();
    FUN_1000b607((char)*(undefined4 *)(unaff_EBP + 8),'\0');
  }
  FUN_1000b926();
  return;
}



void FUN_1000b061(void)

{
  int unaff_EBP;
  
  FUN_1000b480();
  FUN_1000b5ea((char)*(undefined4 *)(unaff_EBP + -0x1c));
  return;
}



void __cdecl FUN_1000b1d9(undefined4 param_1)

{
  undefined4 uVar1;
  
  SetUnhandledExceptionFilter(0);
  UnhandledExceptionFilter(param_1);
  uVar1 = GetCurrentProcess(0xc0000409);
  TerminateProcess(uVar1);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_1000b201(void)

{
  code *pcVar1;
  uint uVar2;
  undefined4 extraout_ECX;
  undefined4 extraout_ECX_00;
  undefined4 uVar3;
  undefined4 unaff_EBX;
  undefined4 unaff_EBP;
  undefined4 unaff_ESI;
  undefined4 unaff_EDI;
  undefined2 in_ES;
  undefined2 in_CS;
  undefined2 in_SS;
  undefined2 in_DS;
  undefined2 in_FS;
  undefined2 in_GS;
  byte bVar4;
  byte bVar5;
  byte in_AF;
  byte bVar6;
  byte bVar7;
  byte in_TF;
  byte in_IF;
  byte bVar8;
  byte in_NT;
  byte in_AC;
  byte in_VIF;
  byte in_VIP;
  byte in_ID;
  ulonglong uVar9;
  undefined4 unaff_retaddr;
  
  uVar9 = IsProcessorFeaturePresent(0x17);
  uVar2 = (uint)uVar9;
  bVar4 = 0;
  bVar8 = 0;
  bVar7 = (int)uVar2 < 0;
  bVar6 = uVar2 == 0;
  bVar5 = (POPCOUNT(uVar2 & 0xff) & 1U) == 0;
  uVar9 = uVar9 & 0xffffffff00000000;
  uVar3 = extraout_ECX;
  if (!(bool)bVar6) {
    pcVar1 = (code *)swi(0x29);
    uVar9 = (*pcVar1)();
    uVar3 = extraout_ECX_00;
  }
  _DAT_10023918 = (undefined4)(uVar9 >> 0x20);
  _DAT_10023920 = (undefined4)uVar9;
  _DAT_10023930 =
       (uint)(in_NT & 1) * 0x4000 | (uint)(bVar8 & 1) * 0x800 | (uint)(in_IF & 1) * 0x200 |
       (uint)(in_TF & 1) * 0x100 | (uint)(bVar7 & 1) * 0x80 | (uint)(bVar6 & 1) * 0x40 |
       (uint)(in_AF & 1) * 0x10 | (uint)(bVar5 & 1) * 4 | (uint)(bVar4 & 1) |
       (uint)(in_ID & 1) * 0x200000 | (uint)(in_VIP & 1) * 0x100000 | (uint)(in_VIF & 1) * 0x80000 |
       (uint)(in_AC & 1) * 0x40000;
  _DAT_10023934 = &stack0x00000004;
  _DAT_10023870 = 0x10001;
  _DAT_10023820 = 0xc0000409;
  _DAT_10023824 = 1;
  _DAT_10023830 = 1;
  DAT_10023834 = 2;
  _DAT_1002382c = unaff_retaddr;
  _DAT_100238fc = in_GS;
  _DAT_10023900 = in_FS;
  _DAT_10023904 = in_ES;
  _DAT_10023908 = in_DS;
  _DAT_1002390c = unaff_EDI;
  _DAT_10023910 = unaff_ESI;
  _DAT_10023914 = unaff_EBX;
  _DAT_1002391c = uVar3;
  _DAT_10023924 = unaff_EBP;
  DAT_10023928 = unaff_retaddr;
  _DAT_1002392c = in_CS;
  _DAT_10023938 = in_SS;
  FUN_1000b1d9(&PTR_DAT_1001b154);
  return;
}



void __cdecl FUN_1000b2fc(uint param_1)

{
  int iVar1;
  
  while( true ) {
    iVar1 = FUN_1000deb7(param_1);
    if (iVar1 != 0) break;
    iVar1 = FUN_1000de21(param_1);
    if (iVar1 == 0) {
      if (param_1 == 0xffffffff) {
        FUN_1000ba28();
      }
      else {
        FUN_1000ba0b();
      }
    }
  }
  return;
}



uint __cdecl FUN_1000b32f(uint param_1)

{
  byte bVar1;
  
  bVar1 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
  return (param_1 >> bVar1 | param_1 << 0x20 - bVar1) ^ DAT_10023004;
}



int __cdecl FUN_1000b34c(int param_1,uint param_2)

{
  int iVar1;
  int iVar2;
  
  iVar1 = *(int *)(param_1 + 0x3c) + param_1;
  iVar2 = iVar1 + 0x18 + (uint)*(ushort *)(iVar1 + 0x14);
  iVar1 = (uint)*(ushort *)(iVar1 + 6) * 0x28 + iVar2;
  while( true ) {
    if (iVar2 == iVar1) {
      return 0;
    }
    if ((*(uint *)(iVar2 + 0xc) <= param_2) &&
       (param_2 < (uint)(*(int *)(iVar2 + 8) + *(int *)(iVar2 + 0xc)))) break;
    iVar2 = iVar2 + 0x28;
  }
  return iVar2;
}



int FUN_1000b390(void)

{
  int iVar1;
  int iVar2;
  bool bVar3;
  uint3 extraout_var;
  int iVar4;
  int unaff_FS_OFFSET;
  
  bVar3 = FUN_1000bbf7();
  if (CONCAT31(extraout_var,bVar3) == 0) {
    return (uint)extraout_var << 8;
  }
  iVar1 = *(int *)(*(int *)(unaff_FS_OFFSET + 0x18) + 4);
  while( true ) {
    iVar4 = 0;
    LOCK();
    iVar2 = iVar1;
    if (DAT_10023b40 != 0) {
      iVar4 = DAT_10023b40;
      iVar2 = DAT_10023b40;
    }
    DAT_10023b40 = iVar2;
    UNLOCK();
    if (iVar4 == 0) break;
    if (iVar1 == iVar4) {
      return CONCAT31((int3)((uint)iVar4 >> 8),1);
    }
  }
  return 0;
}



undefined4 FUN_1000b3c5(void)

{
  bool bVar1;
  undefined3 extraout_var;
  undefined4 uVar2;
  int iVar3;
  uint uVar4;
  
  bVar1 = FUN_1000bbf7();
  if (CONCAT31(extraout_var,bVar1) == 0) {
    iVar3 = FUN_1000bbf3();
    uVar4 = FUN_1000e598(iVar3);
    if (uVar4 != 0) {
      return uVar4 & 0xffffff00;
    }
    uVar2 = thunk_FUN_1000e5a3();
  }
  else {
    uVar2 = FUN_1000ba52();
  }
  return CONCAT31((int3)((uint)uVar2 >> 8),1);
}



bool FUN_1000b3f0(void)

{
  uint uVar1;
  
  uVar1 = FUN_1000b4c6(0);
  return (char)uVar1 != '\0';
}



undefined1 FUN_1000b3fe(void)

{
  bool bVar1;
  
  bVar1 = FUN_1000bf98();
  if (bVar1) {
    bVar1 = FUN_1000eceb();
    if (bVar1) {
      return 1;
    }
    FUN_1000bfa3();
  }
  return 0;
}



undefined1 FUN_1000b41d(void)

{
  FUN_1000ecf6();
  FUN_1000bfa3();
  return 1;
}



void __cdecl
FUN_1000b42a(undefined4 param_1,int param_2,undefined4 param_3,undefined *param_4,int param_5,
            int param_6)

{
  bool bVar1;
  undefined3 extraout_var;
  int iVar2;
  
  bVar1 = FUN_1000bbf7();
  iVar2 = CONCAT31(extraout_var,bVar1);
  if ((iVar2 == 0) && (param_2 == 1)) {
    _guard_check_icall();
    (*(code *)param_4)(param_1,iVar2,param_3);
  }
  FUN_1000dec2(param_5,param_6);
  return;
}



void FUN_1000b45d(void)

{
  bool bVar1;
  undefined3 extraout_var;
  int iVar2;
  
  bVar1 = FUN_1000bbf7();
  if (CONCAT31(extraout_var,bVar1) != 0) {
    FUN_1000eb67();
    return;
  }
  iVar2 = FUN_1000e2a4();
  if (iVar2 != 0) {
    return;
  }
  FUN_1000e068();
  return;
}



void FUN_1000b480(void)

{
  FUN_1000ed10();
  FUN_1000bfd2();
  return;
}



uint __cdecl FUN_1000b48d(int param_1)

{
  uint uVar1;
  undefined4 uVar2;
  
  if (param_1 == 0) {
    DAT_10023b5c = 1;
  }
  FUN_1000ba52();
  uVar1 = FUN_1000bf6a();
  if ((char)uVar1 != '\0') {
    uVar2 = FUN_1000ecd9();
    if ((char)uVar2 != '\0') {
      return CONCAT31((int3)((uint)uVar2 >> 8),1);
    }
    uVar1 = FUN_1000bfae('\0');
  }
  return uVar1 & 0xffffff00;
}



uint __cdecl FUN_1000b4c6(int param_1)

{
  code *pcVar1;
  byte bVar2;
  bool bVar3;
  undefined3 extraout_var;
  uint uVar4;
  int iVar5;
  
  if ((param_1 != 0) && (param_1 != 1)) {
    FUN_1000b75c();
    pcVar1 = (code *)swi(3);
    uVar4 = (*pcVar1)();
    return uVar4;
  }
  bVar3 = FUN_1000bbf7();
  if ((CONCAT31(extraout_var,bVar3) == 0) || (param_1 != 0)) {
    bVar2 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
    DAT_10023b44 = (0xffffffffU >> bVar2 | -1 << 0x20 - bVar2) ^ DAT_10023004;
    uVar4 = CONCAT31((int3)(DAT_10023b44 >> 8),1);
    DAT_10023b48 = DAT_10023b44;
    DAT_10023b4c = DAT_10023b44;
    DAT_10023b50 = DAT_10023b44;
    DAT_10023b54 = DAT_10023b44;
    DAT_10023b58 = DAT_10023b44;
  }
  else {
    uVar4 = FUN_1000eb84(&DAT_10023b44);
    if (uVar4 == 0) {
      iVar5 = FUN_1000eb84(&DAT_10023b50);
      uVar4 = CONCAT31((int3)((uint)-iVar5 >> 8),'\x01' - (iVar5 != 0));
    }
    else {
      uVar4 = uVar4 & 0xffffff00;
    }
  }
  return uVar4;
}



void FUN_1000b55d(void)

{
  int iVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021cf0,8);
  *(undefined4 *)(unaff_EBP + -4) = 0;
  iVar1 = FUN_1000b34c(0x10000000,*(int *)(unaff_EBP + 8) + 0xf0000000);
  if ((iVar1 == 0) || ((*(uint *)(iVar1 + 0x24) & 0x80000000) != 0)) {
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  }
  else {
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  }
  FUN_1000b926();
  return;
}



int __cdecl FUN_1000b5ea(char param_1)

{
  int iVar1;
  bool bVar2;
  undefined3 extraout_var;
  int iVar3;
  
  bVar2 = FUN_1000bbf7();
  iVar1 = DAT_10023b40;
  iVar3 = CONCAT31(extraout_var,bVar2);
  if ((iVar3 != 0) && (param_1 == '\0')) {
    LOCK();
    DAT_10023b40 = 0;
    UNLOCK();
    iVar3 = iVar1;
  }
  return iVar3;
}



undefined4 __cdecl FUN_1000b607(char param_1,char param_2)

{
  undefined4 in_EAX;
  
  if ((DAT_10023b5c == '\0') || (param_2 == '\0')) {
    FUN_1000ecfe();
    in_EAX = FUN_1000bfae(param_1);
  }
  return CONCAT31((int3)((uint)in_EAX >> 8),1);
}



uint __cdecl FUN_1000b62f(uint param_1)

{
  int iVar1;
  byte bVar2;
  
  bVar2 = (byte)DAT_10023004 & 0x1f;
  if (((DAT_10023004 ^ DAT_10023b44) >> bVar2 | (DAT_10023004 ^ DAT_10023b44) << 0x20 - bVar2) ==
      0xffffffff) {
    iVar1 = FUN_1000eb51();
  }
  else {
    iVar1 = FUN_1000ebc1();
  }
  return ~-(uint)(iVar1 != 0) & param_1;
}



int __cdecl FUN_1000b66a(uint param_1)

{
  uint uVar1;
  
  uVar1 = FUN_1000b62f(param_1);
  return (uVar1 != 0) - 1;
}



void FUN_1000b67f(void)

{
  uint uVar1;
  uint local_18;
  uint local_14;
  uint local_10;
  uint local_c;
  uint local_8;
  
  local_10 = 0;
  local_c = 0;
  if ((DAT_10023004 == 0xbb40e64e) || ((DAT_10023004 & 0xffff0000) == 0)) {
    GetSystemTimeAsFileTime(&local_10);
    local_8 = local_c ^ local_10;
    uVar1 = GetCurrentThreadId();
    local_8 = local_8 ^ uVar1;
    uVar1 = GetCurrentProcessId();
    local_8 = local_8 ^ uVar1;
    QueryPerformanceCounter(&local_18);
    DAT_10023004 = local_14 ^ local_18 ^ local_8 ^ (uint)&local_8;
    if (DAT_10023004 == 0xbb40e64e) {
      DAT_10023004 = 0xbb40e64f;
    }
    else if ((DAT_10023004 & 0xffff0000) == 0) {
      DAT_10023004 = DAT_10023004 | (DAT_10023004 | 0x4711) << 0x10;
    }
  }
  DAT_10023000 = ~DAT_10023004;
  return;
}



void FUN_1000b71b(void)

{
  InitializeSListHead(&DAT_10023b60);
  return;
}



undefined * FUN_1000b733(void)

{
  return &DAT_10023b68;
}



void FUN_1000b739(void)

{
  uint *puVar1;
  
  puVar1 = (uint *)FUN_10002d50();
  *puVar1 = *puVar1 | 4;
  puVar1[1] = puVar1[1];
  puVar1 = (uint *)FUN_1000b733();
  *puVar1 = *puVar1 | 2;
  puVar1[1] = puVar1[1];
  return;
}



undefined * FUN_1000b756(void)

{
  return &DAT_1002423c;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_1000b75c(void)

{
  code *pcVar1;
  int iVar2;
  int iVar3;
  int local_328 [39];
  int local_5c [20];
  int *local_c;
  int *local_8;
  
  iVar2 = IsProcessorFeaturePresent();
  if (iVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)();
  }
  _DAT_10023b70 = 0;
  FUN_1000c000(local_328,0,(undefined1 *)0x2cc);
  local_328[0] = 0x10001;
  FUN_1000c000(local_5c,0,(undefined1 *)0x50);
  local_5c[0] = 0x40000015;
  local_5c[1] = 1;
  iVar2 = IsDebuggerPresent();
  local_c = local_5c;
  local_8 = local_328;
  SetUnhandledExceptionFilter();
  iVar3 = UnhandledExceptionFilter();
  if (iVar3 == 0) {
    _DAT_10023b70 = _DAT_10023b70 & -(uint)(iVar2 == 1);
  }
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_1000b877(void)

{
  _DAT_10023b70 = 0;
  return;
}



// WARNING: Removing unreachable block (ram,0x1000b88f)
// WARNING: Removing unreachable block (ram,0x1000b890)
// WARNING: Removing unreachable block (ram,0x1000b896)
// WARNING: Removing unreachable block (ram,0x1000b89f)
// WARNING: Removing unreachable block (ram,0x1000b8a6)

void FUN_1000b87f(void)

{
  return;
}



void _guard_check_icall(void)

{
  return;
}



// WARNING: Unable to track spacebase fully for stack
// WARNING: Variable defined which should be unmapped: param_2

void __cdecl FUN_1000b8e0(undefined4 param_1,int param_2)

{
  int iVar1;
  undefined4 unaff_EBX;
  undefined4 unaff_ESI;
  undefined4 unaff_EDI;
  int *unaff_FS_OFFSET;
  undefined4 unaff_retaddr;
  uint auStack_1c [5];
  undefined1 local_8 [8];
  
  iVar1 = -param_2;
  *(undefined4 *)((int)auStack_1c + iVar1 + 0x10) = unaff_EBX;
  *(undefined4 *)((int)auStack_1c + iVar1 + 0xc) = unaff_ESI;
  *(undefined4 *)((int)auStack_1c + iVar1 + 8) = unaff_EDI;
  *(uint *)((int)auStack_1c + iVar1 + 4) = DAT_10023004 ^ (uint)&param_2;
  *(undefined4 *)((int)auStack_1c + iVar1) = unaff_retaddr;
  *unaff_FS_OFFSET = (int)local_8;
  return;
}



void FUN_1000b926(void)

{
  undefined4 *unaff_EBP;
  undefined4 *unaff_FS_OFFSET;
  undefined4 unaff_retaddr;
  
  *unaff_FS_OFFSET = unaff_EBP[-4];
  *unaff_EBP = unaff_retaddr;
  return;
}



undefined4 * __thiscall FUN_1000b93b(void *this,int param_1)

{
  FUN_1000b9a1(this,param_1);
  *(undefined ***)this = &PTR_FUN_1001b180;
  return this;
}



undefined4 * __fastcall FUN_1000b956(undefined4 *param_1)

{
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[1] = "bad allocation";
  *param_1 = &PTR_FUN_1001b180;
  return param_1;
}



undefined4 * __thiscall FUN_1000b96e(void *this,int param_1)

{
  FUN_1000b9a1(this,param_1);
  *(undefined ***)this = &PTR_FUN_1001b19c;
  return this;
}



undefined4 * __fastcall FUN_1000b989(undefined4 *param_1)

{
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[1] = "bad array new length";
  *param_1 = &PTR_FUN_1001b19c;
  return param_1;
}



undefined4 * __thiscall FUN_1000b9a1(void *this,int param_1)

{
  *(undefined ***)this = &PTR_FUN_1001b160;
  *(int *)((int)this + 4) = 0;
  *(undefined4 *)((int)this + 8) = 0;
  FUN_1000c15a((int *)(param_1 + 4),(int *)((int)this + 4));
  return this;
}



undefined4 * __thiscall FUN_1000b9de(void *this,byte param_1)

{
  *(undefined ***)this = &PTR_FUN_1001b160;
  FUN_1000c1bd((int *)((int)this + 4));
  if ((param_1 & 1) != 0) {
    FUN_1000bc04((int)this);
  }
  return this;
}



void FUN_1000ba0b(void)

{
  code *pcVar1;
  int local_10 [3];
  
  FUN_1000b956(local_10);
  FUN_1000c1dc(local_10,&DAT_10021d0c);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}



void FUN_1000ba28(void)

{
  code *pcVar1;
  int local_10 [3];
  
  FUN_1000b989(local_10);
  FUN_1000c1dc(local_10,&DAT_10021d60);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}



// WARNING: Removing unreachable block (ram,0x1000ba93)
// WARNING: Removing unreachable block (ram,0x1000bb4a)
// WARNING: Removing unreachable block (ram,0x1000bad4)

undefined4 FUN_1000ba52(void)

{
  int *piVar1;
  uint *puVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  uint in_XCR0;
  uint local_18;
  
  DAT_10023b74 = 0;
  DAT_10023010 = DAT_10023010 | 1;
  iVar4 = IsProcessorFeaturePresent(10);
  uVar3 = DAT_10023010;
  if (iVar4 != 0) {
    local_18 = 0;
    DAT_10023010 = DAT_10023010 | 2;
    DAT_10023b74 = 1;
    piVar1 = (int *)cpuid_basic_info(0);
    puVar2 = (uint *)cpuid_Version_info(1);
    uVar6 = puVar2[3];
    if (((piVar1[2] == 0x49656e69 && piVar1[3] == 0x6c65746e) && piVar1[1] == 0x756e6547) &&
       (((((uVar5 = *puVar2 & 0xfff3ff0, uVar5 == 0x106c0 || (uVar5 == 0x20660)) ||
          (uVar5 == 0x20670)) || ((uVar5 == 0x30650 || (uVar5 == 0x30660)))) || (uVar5 == 0x30670)))
       ) {
      DAT_10023b78 = DAT_10023b78 | 1;
    }
    if (6 < *piVar1) {
      iVar4 = cpuid_Extended_Feature_Enumeration_info(7);
      local_18 = *(uint *)(iVar4 + 4);
      if ((local_18 & 0x200) != 0) {
        DAT_10023b78 = DAT_10023b78 | 2;
      }
    }
    if ((uVar6 & 0x100000) != 0) {
      DAT_10023010 = uVar3 | 6;
      DAT_10023b74 = 2;
      if ((((uVar6 & 0x8000000) != 0) && ((uVar6 & 0x10000000) != 0)) && ((in_XCR0 & 6) == 6)) {
        DAT_10023010 = uVar3 | 0xe;
        DAT_10023b74 = 3;
        if ((local_18 & 0x20) != 0) {
          DAT_10023010 = uVar3 | 0x2e;
          DAT_10023b74 = 5;
        }
      }
    }
  }
  return 0;
}



undefined4 FUN_1000bbf3(void)

{
  return 1;
}



bool FUN_1000bbf7(void)

{
  return DAT_10024238 != 0;
}



void _guard_check_icall(void)

{
  return;
}



void __cdecl FUN_1000bc04(int param_1)

{
  thunk_FUN_1000ed63(param_1);
  return;
}



undefined4 * __thiscall FUN_1000bc12(void *this,byte param_1)

{
  *(undefined ***)this = &PTR_FUN_1001b1c0;
  if ((param_1 & 1) != 0) {
    FUN_1000bc04((int)this);
  }
  return this;
}



void __cdecl thunk_FUN_1000ed63(int param_1)

{
  int iVar1;
  int *piVar2;
  
  if (param_1 != 0) {
    iVar1 = HeapFree(DAT_100241ec,0,param_1);
    if (iVar1 == 0) {
      piVar2 = FUN_1000f661();
      iVar1 = GetLastError();
      iVar1 = FUN_1000f5e8(iVar1);
      *piVar2 = iVar1;
    }
  }
  return;
}



void __cdecl FUN_1000bc3a(undefined4 param_1,undefined2 *param_2,int param_3)

{
  int iVar1;
  
  iVar1 = GetModuleFileNameW(param_1,param_2,param_3);
  if (param_3 != 0) {
    if (iVar1 == 0) {
      *param_2 = 0;
    }
    if (iVar1 == param_3) {
      iVar1 = GetLastError();
      if (iVar1 == 0) {
        param_2[param_3 + -1] = 0;
      }
    }
  }
  return;
}



void __cdecl FUN_1000bc74(undefined4 param_1)

{
  uint uVar1;
  undefined4 local_250 [8];
  undefined4 local_230 [4];
  undefined4 local_220 [4];
  short local_210 [260];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  FUN_1000bc3a(param_1,local_210,0x104);
  if ((5 < DAT_10023018) && (uVar1 = FUN_1000119b(0x10023018,0,0x2000), (char)uVar1 != '\0')) {
    FUN_100010a7(local_230,"Main Invoked.");
    FUN_100010df(local_220,local_210);
    FUN_100011d7(0x10023018,(undefined4 *)&DAT_10021821,0,0,4,local_250);
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000bd10(undefined4 param_1)

{
  uint uVar1;
  undefined4 local_250 [8];
  undefined4 local_230 [4];
  undefined4 local_220 [4];
  short local_210 [260];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  FUN_1000bc3a(param_1,local_210,0x104);
  if ((5 < DAT_10023018) && (uVar1 = FUN_1000119b(0x10023018,0,0x2000), (char)uVar1 != '\0')) {
    FUN_100010a7(local_230,"Main Returned.");
    FUN_100010df(local_220,local_210);
    FUN_100011d7(0x10023018,(undefined4 *)&DAT_1002185d,0,0,4,local_250);
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_1000bdac(void)

{
  FUN_10001000(0x10023018,0,0,0);
  return;
}



void FUN_1000bdbf(void)

{
  FUN_10001088(0x10023018);
  return;
}



void __cdecl FUN_1000bdd0(int *param_1,int param_2)

{
  if (*param_1 != -2) {
    FUN_1000ae71(param_1[1] + param_2 ^ *(uint *)(*param_1 + param_2));
  }
  FUN_1000ae71(param_1[3] + param_2 ^ *(uint *)(param_1[2] + param_2));
  return;
}



undefined4 __cdecl FUN_1000be10(int *param_1,int param_2,undefined4 param_3)

{
  uint uVar1;
  code *pcVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  uint uVar6;
  int *piVar7;
  undefined4 uVar8;
  int *local_20;
  undefined4 local_1c;
  int *local_18;
  int local_14;
  undefined4 local_10;
  int *local_c;
  char local_5;
  
  local_5 = '\0';
  iVar5 = param_2 + 0x10;
  local_c = (int *)(*(uint *)(param_2 + 8) ^ DAT_10023004);
  local_10 = 1;
  local_14 = iVar5;
  FUN_1000bdd0(local_c,iVar5);
  _guard_check_icall();
  if ((*(byte *)(param_1 + 1) & 0x66) == 0) {
    local_20 = param_1;
    local_1c = param_3;
    *(int ***)(param_2 + -4) = &local_20;
    uVar6 = *(uint *)(param_2 + 0xc);
    if (*(uint *)(param_2 + 0xc) == 0xfffffffe) {
      return local_10;
    }
    do {
      iVar3 = uVar6 * 3 + 4;
      uVar1 = local_c[iVar3];
      local_18 = local_c + iVar3;
      if ((undefined *)local_18[1] != (undefined *)0x0) {
        iVar3 = FUN_1000c6fe((undefined *)local_18[1]);
        local_5 = '\x01';
        if (iVar3 < 0) {
          local_10 = 0;
          goto LAB_1000bf25;
        }
        if (0 < iVar3) {
          if (((*param_1 == -0x1f928c9d) && (DAT_10024240 != (code *)0x0)) &&
             (uVar4 = FUN_10018770(0x10024240), pcVar2 = DAT_10024240, uVar4 != 0)) {
            uVar8 = 1;
            piVar7 = param_1;
            _guard_check_icall();
            (*pcVar2)(piVar7,uVar8);
            iVar5 = local_14;
          }
          FUN_1000c72e(param_2,param_1);
          if (*(uint *)(param_2 + 0xc) != uVar6) {
            FUN_1000c747(param_2,uVar6,iVar5,&DAT_10023004);
          }
          *(uint *)(param_2 + 0xc) = uVar1;
          FUN_1000bdd0(local_c,iVar5);
          FUN_1000c715((undefined *)local_18[2]);
          pcVar2 = (code *)swi(3);
          uVar8 = (*pcVar2)();
          return uVar8;
        }
      }
      uVar6 = uVar1;
    } while (uVar1 != 0xfffffffe);
    if (local_5 == '\0') {
      return local_10;
    }
  }
  else {
    if (*(int *)(param_2 + 0xc) == -2) {
      return local_10;
    }
    FUN_1000c747(param_2,0xfffffffe,iVar5,&DAT_10023004);
  }
LAB_1000bf25:
  FUN_1000bdd0(local_c,iVar5);
  return local_10;
}



uint FUN_1000bf6a(void)

{
  uint uVar1;
  undefined4 uVar2;
  
  FUN_1000c8fb();
  FUN_1000c5a2();
  uVar1 = FUN_1000c890();
  if ((char)uVar1 != '\0') {
    uVar2 = FUN_1000c842();
    if ((char)uVar2 != '\0') {
      uVar2 = FUN_1000bdac();
      return CONCAT31((int3)((uint)uVar2 >> 8),1);
    }
    uVar1 = FUN_1000c8cc();
  }
  return uVar1 & 0xffffff00;
}



bool FUN_1000bf98(void)

{
  int iVar1;
  
  iVar1 = FUN_1000c7b0();
  return iVar1 != 0;
}



undefined1 FUN_1000bfa3(void)

{
  FUN_1000c77a((undefined *)0x0);
  return 1;
}



undefined4 __cdecl FUN_1000bfae(char param_1)

{
  undefined4 uVar1;
  
  uVar1 = FUN_1000bdbf();
  if (param_1 == '\0') {
    FUN_1000c875();
    FUN_1000c8cc();
    uVar1 = FUN_1000c5c6('\0');
  }
  return CONCAT31((int3)((uint)uVar1 >> 8),1);
}



undefined4 FUN_1000bfd2(void)

{
  undefined4 uVar1;
  
  uVar1 = FUN_1000c875();
  return CONCAT31((int3)((uint)uVar1 >> 8),1);
}



void __cdecl FUN_1000bfda(undefined4 param_1)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  
  puVar2 = (undefined4 *)InterlockedFlushSList(param_1);
  while (puVar2 != (undefined4 *)0x0) {
    puVar1 = (undefined4 *)*puVar2;
    FUN_1000ed63((int)puVar2);
    puVar2 = puVar1;
  }
  return;
}



int * __cdecl FUN_1000c000(int *param_1,byte param_2,undefined1 *param_3)

{
  int iVar1;
  int *piVar2;
  
  if (param_3 == (undefined1 *)0x0) {
    return param_1;
  }
  iVar1 = (uint)param_2 * 0x1010101;
  piVar2 = param_1;
  if (0x20 < (int)param_3) {
    if (0x7f < (int)param_3) {
      if ((DAT_10023b78 >> 1 & 1) != 0) {
        for (; param_3 != (undefined1 *)0x0; param_3 = param_3 + -1) {
          *(char *)piVar2 = (char)iVar1;
          piVar2 = (int *)((int)piVar2 + 1);
        }
        return param_1;
      }
      if ((DAT_10023010 >> 1 & 1) == 0) goto joined_r0x1000c10b;
      *param_1 = iVar1;
      param_1[1] = iVar1;
      param_1[2] = iVar1;
      param_1[3] = iVar1;
      piVar2 = (int *)((uint)(param_1 + 4) & 0xfffffff0);
      param_3 = param_3 + (int)param_1 + -(int)piVar2;
      if (0x80 < (int)param_3) {
        do {
          *piVar2 = iVar1;
          piVar2[1] = iVar1;
          piVar2[2] = iVar1;
          piVar2[3] = iVar1;
          piVar2[4] = iVar1;
          piVar2[5] = iVar1;
          piVar2[6] = iVar1;
          piVar2[7] = iVar1;
          piVar2[8] = iVar1;
          piVar2[9] = iVar1;
          piVar2[10] = iVar1;
          piVar2[0xb] = iVar1;
          piVar2[0xc] = iVar1;
          piVar2[0xd] = iVar1;
          piVar2[0xe] = iVar1;
          piVar2[0xf] = iVar1;
          piVar2[0x10] = iVar1;
          piVar2[0x11] = iVar1;
          piVar2[0x12] = iVar1;
          piVar2[0x13] = iVar1;
          piVar2[0x14] = iVar1;
          piVar2[0x15] = iVar1;
          piVar2[0x16] = iVar1;
          piVar2[0x17] = iVar1;
          piVar2[0x18] = iVar1;
          piVar2[0x19] = iVar1;
          piVar2[0x1a] = iVar1;
          piVar2[0x1b] = iVar1;
          piVar2[0x1c] = iVar1;
          piVar2[0x1d] = iVar1;
          piVar2[0x1e] = iVar1;
          piVar2[0x1f] = iVar1;
          piVar2 = piVar2 + 0x20;
          param_3 = param_3 + -0x80;
        } while (((uint)param_3 & 0xffffff00) != 0);
        goto LAB_1000c0d0;
      }
    }
    if ((DAT_10023010 >> 1 & 1) != 0) {
LAB_1000c0d0:
      if ((undefined1 *)0x1f < param_3) {
        do {
          *piVar2 = iVar1;
          piVar2[1] = iVar1;
          piVar2[2] = iVar1;
          piVar2[3] = iVar1;
          piVar2[4] = iVar1;
          piVar2[5] = iVar1;
          piVar2[6] = iVar1;
          piVar2[7] = iVar1;
          piVar2 = piVar2 + 8;
          param_3 = param_3 + -0x20;
        } while ((undefined1 *)0x1f < param_3);
        if (((uint)param_3 & 0x1f) == 0) {
          return param_1;
        }
      }
      piVar2 = (int *)(param_3 + -0x20 + (int)piVar2);
      *piVar2 = iVar1;
      piVar2[1] = iVar1;
      piVar2[2] = iVar1;
      piVar2[3] = iVar1;
      piVar2[4] = iVar1;
      piVar2[5] = iVar1;
      piVar2[6] = iVar1;
      piVar2[7] = iVar1;
      return param_1;
    }
  }
joined_r0x1000c10b:
  for (; ((uint)param_3 & 3) != 0; param_3 = param_3 + -1) {
    *(char *)piVar2 = (char)iVar1;
    piVar2 = (int *)((int)piVar2 + 1);
  }
  if (((uint)param_3 & 4) != 0) {
    *piVar2 = iVar1;
    piVar2 = piVar2 + 1;
    param_3 = param_3 + -4;
  }
  for (; ((uint)param_3 & 0xfffffff8) != 0; param_3 = param_3 + -8) {
    *piVar2 = iVar1;
    piVar2[1] = iVar1;
    piVar2 = piVar2 + 2;
  }
  return param_1;
}



void __cdecl FUN_1000c15a(int *param_1,int *param_2)

{
  char *pcVar1;
  char cVar2;
  char *pcVar3;
  char *pcVar4;
  
  if (((char)param_1[1] == '\0') || (pcVar4 = (char *)*param_1, pcVar4 == (char *)0x0)) {
    *param_2 = *param_1;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  else {
    pcVar1 = pcVar4 + 1;
    do {
      cVar2 = *pcVar4;
      pcVar4 = pcVar4 + 1;
    } while (cVar2 != '\0');
    pcVar3 = (char *)FUN_1000deb7((uint)(pcVar4 + (1 - (int)pcVar1)));
    if (pcVar3 != (char *)0x0) {
      FUN_1000edeb(pcVar3,(int)(pcVar4 + (1 - (int)pcVar1)),*param_1);
      *param_2 = (int)pcVar3;
      *(undefined1 *)(param_2 + 1) = 1;
    }
    thunk_FUN_1000ed63(0);
  }
  return;
}



void __cdecl FUN_1000c1bd(int *param_1)

{
  if ((char)param_1[1] != '\0') {
    thunk_FUN_1000ed63(*param_1);
  }
  *param_1 = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  return;
}



void FUN_1000c1dc(int *param_1,byte *param_2)

{
  code *pcVar1;
  int iVar2;
  int *piVar3;
  undefined4 *puVar4;
  undefined4 *puVar5;
  undefined4 local_24 [4];
  undefined4 local_14;
  undefined4 local_10;
  int *local_c;
  byte *local_8;
  
  puVar4 = &DAT_1001b1f0;
  puVar5 = local_24;
  for (iVar2 = 8; iVar2 != 0; iVar2 = iVar2 + -1) {
    *puVar5 = *puVar4;
    puVar4 = puVar4 + 1;
    puVar5 = puVar5 + 1;
  }
  if ((param_2 != (byte *)0x0) && ((*param_2 & 0x10) != 0)) {
    piVar3 = (int *)(*param_1 + -4);
    pcVar1 = *(code **)(*piVar3 + 0x20);
    param_2 = *(byte **)(*piVar3 + 0x18);
    _guard_check_icall();
    (*pcVar1)(piVar3);
  }
  local_c = param_1;
  if ((param_2 != (byte *)0x0) && ((*param_2 & 8) != 0)) {
    local_10 = 0x1994000;
  }
  local_8 = param_2;
  RaiseException(local_24[0],local_24[1],local_14,&local_10);
  return;
}



uint __cdecl FUN_1000c24a(int param_1,undefined4 param_2,int *param_3,int *param_4)

{
  uint *puVar1;
  uint uVar2;
  byte bVar3;
  uint uVar4;
  
  puVar1 = &DAT_10023b8c + param_1;
  LOCK();
  uVar4 = *puVar1;
  if (uVar4 == 0) {
    *puVar1 = 0;
    uVar4 = 0;
  }
  UNLOCK();
  bVar3 = (byte)DAT_10023004 & 0x1f;
  uVar4 = (DAT_10023004 ^ uVar4) >> bVar3 | (DAT_10023004 ^ uVar4) << 0x20 - bVar3;
  if (uVar4 != 0xffffffff) {
    if (uVar4 != 0) {
      return uVar4;
    }
    for (; param_3 != param_4; param_3 = param_3 + 1) {
      uVar4 = FUN_1000c2ea(*param_3);
      if (uVar4 != 0) goto LAB_1000c2a6;
    }
    uVar4 = 0;
LAB_1000c2a6:
    if ((uVar4 != 0) && (uVar4 = GetProcAddress(uVar4,param_2), uVar4 != 0)) {
      uVar2 = FUN_1000b32f(uVar4);
      LOCK();
      *puVar1 = uVar2;
      UNLOCK();
      return uVar4;
    }
    bVar3 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
    LOCK();
    *puVar1 = (0xffffffffU >> bVar3 | -1 << 0x20 - bVar3) ^ DAT_10023004;
    UNLOCK();
  }
  return 0;
}



uint __cdecl FUN_1000c2ea(int param_1)

{
  uint *puVar1;
  uint uVar2;
  undefined *puVar3;
  uint uVar4;
  int iVar5;
  
  puVar1 = &DAT_10023b7c + param_1;
  LOCK();
  uVar4 = *puVar1;
  if (uVar4 == 0) {
    *puVar1 = 0;
    uVar4 = 0;
  }
  UNLOCK();
  if (uVar4 == 0) {
    puVar3 = (&PTR_u_advapi32_1001b210)[param_1];
    uVar4 = LoadLibraryExW(puVar3,0,0x800);
    if (uVar4 == 0) {
      iVar5 = GetLastError();
      if (iVar5 == 0x57) {
        uVar4 = LoadLibraryExW(puVar3,0,0);
      }
      else {
        uVar4 = 0;
      }
      if (uVar4 == 0) {
        LOCK();
        *puVar1 = 0xffffffff;
        UNLOCK();
        return 0;
      }
    }
    LOCK();
    uVar2 = *puVar1;
    *puVar1 = uVar4;
    UNLOCK();
    if (uVar2 != 0) {
      FreeLibrary(uVar4);
    }
  }
  else {
    uVar4 = -(uint)(uVar4 != 0xffffffff) & uVar4;
  }
  return uVar4;
}



undefined4 __cdecl
FUN_1000c36b(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  code *pcVar1;
  undefined4 uVar2;
  
  pcVar1 = (code *)FUN_1000c24a(0,"EventRegister",(int *)&DAT_1001b2c0,(int *)"EventRegister");
  if (pcVar1 == (code *)0x0) {
    uVar2 = 0x32;
  }
  else {
    _guard_check_icall();
    uVar2 = (*pcVar1)(param_1,param_2,param_3,param_4);
  }
  return uVar2;
}



undefined4 __cdecl
FUN_1000c3ab(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
            undefined4 param_5)

{
  code *pcVar1;
  undefined4 uVar2;
  
  pcVar1 = (code *)FUN_1000c24a(1,"EventSetInformation",(int *)&DAT_1001b2d4,
                                (int *)"EventSetInformation");
  if (pcVar1 == (code *)0x0) {
    uVar2 = 0x32;
  }
  else {
    _guard_check_icall();
    uVar2 = (*pcVar1)(param_1,param_2,param_3,param_4,param_5);
  }
  return uVar2;
}



undefined4 __cdecl FUN_1000c3ee(undefined4 param_1,undefined4 param_2)

{
  code *pcVar1;
  undefined4 uVar2;
  
  pcVar1 = (code *)FUN_1000c24a(2,"EventUnregister",(int *)&DAT_1001b2ec,(int *)"EventUnregister");
  if (pcVar1 == (code *)0x0) {
    uVar2 = 0x32;
  }
  else {
    _guard_check_icall();
    uVar2 = (*pcVar1)(param_1,param_2);
  }
  return uVar2;
}



undefined4 __cdecl
FUN_1000c428(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
            undefined4 param_5,undefined4 param_6,undefined4 param_7)

{
  code *pcVar1;
  undefined4 uVar2;
  
  pcVar1 = (code *)FUN_1000c24a(3,"EventWriteTransfer",(int *)&DAT_1001b300,
                                (int *)"EventWriteTransfer");
  if (pcVar1 == (code *)0x0) {
    uVar2 = 0x32;
  }
  else {
    _guard_check_icall();
    uVar2 = (*pcVar1)(param_1,param_2,param_3,param_4,param_5,param_6,param_7);
  }
  return uVar2;
}



void __cdecl FUN_1000c471(undefined4 param_1)

{
  code *pcVar1;
  
  pcVar1 = (code *)FUN_1000c24a(4,"FlsAlloc",(int *)&DAT_1001b318,(int *)"FlsAlloc");
  if (pcVar1 != (code *)0x0) {
    _guard_check_icall();
    (*pcVar1)(param_1);
    return;
  }
                    // WARNING: Could not recover jumptable at 0x1000c4a5. Too many branches
                    // WARNING: Treating indirect jump as call
  TlsAlloc();
  return;
}



void __cdecl FUN_1000c4ab(undefined4 param_1)

{
  code *pcVar1;
  
  pcVar1 = (code *)FUN_1000c24a(5,"FlsFree",(int *)&DAT_1001b32c,(int *)"FlsFree");
  if (pcVar1 == (code *)0x0) {
    TlsFree(param_1);
  }
  else {
    _guard_check_icall();
    (*pcVar1)();
  }
  return;
}



void __cdecl FUN_1000c4e5(undefined4 param_1)

{
  code *pcVar1;
  
  pcVar1 = (code *)FUN_1000c24a(6,"FlsGetValue",(int *)&DAT_1001b33c,(int *)"FlsGetValue");
  if (pcVar1 == (code *)0x0) {
    TlsGetValue(param_1);
  }
  else {
    _guard_check_icall();
    (*pcVar1)();
  }
  return;
}



void __cdecl FUN_1000c51f(undefined4 param_1,undefined4 param_2)

{
  code *pcVar1;
  
  pcVar1 = (code *)FUN_1000c24a(7,"FlsSetValue",(int *)&DAT_1001b350,(int *)"FlsSetValue");
  if (pcVar1 == (code *)0x0) {
    TlsSetValue(param_1,param_2);
  }
  else {
    _guard_check_icall();
    (*pcVar1)();
  }
  return;
}



void __cdecl FUN_1000c55c(undefined4 param_1,undefined4 param_2,undefined4 param_3)

{
  code *pcVar1;
  
  pcVar1 = (code *)FUN_1000c24a(8,"InitializeCriticalSectionEx",(int *)&DAT_1001b364,
                                (int *)"InitializeCriticalSectionEx");
  if (pcVar1 == (code *)0x0) {
    InitializeCriticalSectionAndSpinCount(param_1,param_2);
  }
  else {
    _guard_check_icall();
    (*pcVar1)(param_1,param_2,param_3);
  }
  return;
}



void FUN_1000c5a2(void)

{
  byte bVar1;
  uint uVar2;
  int iVar3;
  uint *puVar4;
  
  bVar1 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
  uVar2 = (0U >> bVar1 | 0 << 0x20 - bVar1) ^ DAT_10023004;
  puVar4 = &DAT_10023b8c;
  for (iVar3 = 9; iVar3 != 0; iVar3 = iVar3 + -1) {
    *puVar4 = uVar2;
    puVar4 = puVar4 + 1;
  }
  return;
}



void __cdecl FUN_1000c5c6(char param_1)

{
  int *piVar1;
  
  if (param_1 == '\0') {
    piVar1 = &DAT_10023b7c;
    do {
      if (*piVar1 != 0) {
        if (*piVar1 != -1) {
          FreeLibrary(*piVar1);
        }
        *piVar1 = 0;
      }
      piVar1 = piVar1 + 1;
    } while (piVar1 != &DAT_10023b8c);
  }
  return;
}



void __cdecl FUN_1000c600(uint *param_1,int param_2,uint param_3)

{
  undefined4 *puVar1;
  uint uVar2;
  undefined4 *unaff_FS_OFFSET;
  undefined4 uStack_28;
  undefined1 *puStack_24;
  uint local_20;
  uint uStack_1c;
  int iStack_18;
  uint *puStack_14;
  
  puStack_14 = param_1;
  iStack_18 = param_2;
  uStack_1c = param_3;
  puStack_24 = &LAB_1000c690;
  uStack_28 = *unaff_FS_OFFSET;
  local_20 = DAT_10023004 ^ (uint)&uStack_28;
  *unaff_FS_OFFSET = &uStack_28;
  while( true ) {
    uVar2 = *(uint *)(param_2 + 0xc);
    if ((uVar2 == 0xfffffffe) || ((param_3 != 0xfffffffe && (uVar2 <= param_3)))) break;
    puVar1 = (undefined4 *)((*(uint *)(param_2 + 8) ^ *param_1) + 0x10 + uVar2 * 0xc);
    *(undefined4 *)(param_2 + 0xc) = *puVar1;
    if (puVar1[1] == 0) {
      FUN_1000ca35(0x101);
      FUN_1000ca54();
    }
  }
  *unaff_FS_OFFSET = uStack_28;
  return;
}



void __fastcall FUN_1000c6fe(undefined *param_1)

{
  (*(code *)param_1)();
  return;
}



void __fastcall FUN_1000c715(undefined *UNRECOVERED_JUMPTABLE)

{
  FUN_1000ca35(1);
                    // WARNING: Could not recover jumptable at 0x1000c72c. Too many branches
                    // WARNING: Treating indirect jump as call
  (*(code *)UNRECOVERED_JUMPTABLE)();
  return;
}



void __fastcall FUN_1000c72e(undefined4 param_1,undefined4 param_2)

{
  RtlUnwind(param_1,0x1000c742,param_2,0);
  return;
}



void __fastcall FUN_1000c747(int param_1,uint param_2,undefined4 param_3,uint *param_4)

{
  FUN_1000c600(param_4,param_1,param_2);
  return;
}



void FUN_1000c75e(undefined *param_1)

{
  if ((param_1 != (undefined *)0x0) && (param_1 != &DAT_10023bb0)) {
    FUN_1000ed63((int)param_1);
  }
  return;
}



void __cdecl FUN_1000c77a(undefined *param_1)

{
  if (DAT_10023060 != -1) {
    if (param_1 == (undefined *)0x0) {
      param_1 = (undefined *)FUN_1000c4e5(DAT_10023060);
    }
    FUN_1000c51f(DAT_10023060,0);
    FUN_1000c75e(param_1);
  }
  return;
}



int FUN_1000c7b0(void)

{
  undefined4 uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  
  if (DAT_10023060 == -1) {
    return 0;
  }
  uVar1 = GetLastError();
  iVar2 = FUN_1000c4e5(DAT_10023060);
  if (iVar2 == -1) {
LAB_1000c7f0:
    iVar2 = 0;
    goto LAB_1000c836;
  }
  if (iVar2 != 0) goto LAB_1000c836;
  iVar2 = FUN_1000c51f(DAT_10023060,0xffffffff);
  if (iVar2 == 0) goto LAB_1000c7f0;
  iVar3 = FUN_1000ee88(1,0x28);
  if (iVar3 == 0) {
LAB_1000c818:
    FUN_1000c51f(DAT_10023060,0);
    iVar2 = 0;
    iVar4 = iVar3;
  }
  else {
    iVar2 = FUN_1000c51f(DAT_10023060,iVar3);
    if (iVar2 == 0) goto LAB_1000c818;
    iVar4 = 0;
    iVar2 = iVar3;
  }
  FUN_1000ed63(iVar4);
LAB_1000c836:
  SetLastError(uVar1);
  return iVar2;
}



uint FUN_1000c842(void)

{
  uint uVar1;
  int iVar2;
  
  uVar1 = FUN_1000c471(FUN_1000c75e);
  DAT_10023060 = uVar1;
  if (uVar1 != 0xffffffff) {
    iVar2 = FUN_1000c51f(uVar1,&DAT_10023bb0);
    if (iVar2 != 0) {
      return CONCAT31((int3)((uint)iVar2 >> 8),1);
    }
    uVar1 = FUN_1000c875();
  }
  return uVar1 & 0xffffff00;
}



undefined4 FUN_1000c875(void)

{
  int iVar1;
  
  iVar1 = DAT_10023060;
  if (DAT_10023060 != -1) {
    iVar1 = FUN_1000c4ab(DAT_10023060);
    DAT_10023060 = -1;
  }
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



undefined4 FUN_1000c890(void)

{
  int iVar1;
  uint uVar2;
  undefined *puVar3;
  
  puVar3 = &DAT_10023bd8;
  uVar2 = 0;
  do {
    iVar1 = FUN_1000c55c(puVar3,4000,0);
    if (iVar1 == 0) {
      uVar2 = FUN_1000c8cc();
      return uVar2 & 0xffffff00;
    }
    DAT_10023bf0 = DAT_10023bf0 + 1;
    uVar2 = uVar2 + 0x18;
    puVar3 = puVar3 + 0x18;
  } while (uVar2 < 0x18);
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



undefined4 FUN_1000c8cc(void)

{
  undefined4 in_EAX;
  int iVar1;
  undefined *puVar2;
  
  if (DAT_10023bf0 != 0) {
    puVar2 = &DAT_10023bc0 + DAT_10023bf0 * 0x18;
    iVar1 = DAT_10023bf0;
    do {
      in_EAX = DeleteCriticalSection(puVar2);
      DAT_10023bf0 = DAT_10023bf0 + -1;
      puVar2 = puVar2 + -0x18;
      iVar1 = iVar1 + -1;
    } while (iVar1 != 0);
  }
  return CONCAT31((int3)((uint)in_EAX >> 8),1);
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_1000c8fb(void)

{
  byte bVar1;
  
  bVar1 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
  _DAT_10023bf4 = (0U >> bVar1 | 0 << 0x20 - bVar1) ^ DAT_10023004;
  return;
}



void __cdecl FUN_1000c920(undefined4 param_1)

{
  RtlUnwind(param_1,0x1000c938,0,0,&stack0xfffffffc);
  return;
}



undefined4 FUN_1000ca35(undefined4 param_1)

{
  undefined4 in_EAX;
  undefined4 unaff_EBP;
  
  DAT_10023078 = param_1;
  DAT_10023074 = in_EAX;
  DAT_1002307c = unaff_EBP;
  return in_EAX;
}



void FUN_1000ca54(void)

{
  code *in_EAX;
  
  (*in_EAX)();
  return;
}



// WARNING: Type propagation algorithm not settling

void __cdecl
FUN_1000ca57(uint param_1,undefined4 param_2,undefined4 *******param_3,int param_4,int param_5,
            int *param_6,undefined4 param_7)

{
  undefined4 *************pppppppppppppuVar1;
  undefined4 *puVar2;
  uint uVar3;
  int local_488;
  undefined1 local_484 [8];
  char local_47c;
  uint local_478;
  undefined4 *************local_474;
  int local_470;
  int local_46c;
  undefined4 local_468;
  undefined4 *************local_464;
  uint local_460 [16];
  undefined1 local_420 [1048];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  local_464 = (undefined4 *************)param_3;
  if ((param_5 == 0) || ((param_4 != 0 && (param_3 == (undefined4 *******)0x0)))) {
    puVar2 = FUN_1000f661();
    *puVar2 = 0x16;
    FUN_1000f38f();
    goto LAB_1000cba8;
  }
  FUN_1000ceb0(&local_488,param_6);
  pppppppppppppuVar1 = local_464;
  local_478 = param_1 & 2;
  local_474 = local_464;
  local_470 = param_4;
  local_46c = 0;
  if ((local_478 != 0) || (local_468 = 0, local_464 == (undefined4 *************)0x0)) {
    local_468 = 1;
  }
  local_464 = &local_474;
  FUN_1000ce7b(local_460,&local_464,param_1,param_2,param_5,local_484,param_7);
  uVar3 = FUN_1000d0b2(local_460);
  if (pppppppppppppuVar1 != (undefined4 *************)0x0) {
    if ((param_1 & 1) == 0) {
      if (local_478 == 0) {
        if (param_4 != 0) {
          if (local_46c != param_4) goto LAB_1000cb80;
LAB_1000cbcd:
          *(undefined1 *)((int)pppppppppppppuVar1 + param_4 + -1) = 0;
        }
      }
      else if (param_4 != 0) {
        if (-1 < (int)uVar3) {
          if (local_46c == param_4) goto LAB_1000cbcd;
          goto LAB_1000cb80;
        }
        *(undefined1 *)pppppppppppppuVar1 = 0;
      }
    }
    else if (((param_4 != 0) || (uVar3 == 0)) && (local_46c != param_4)) {
LAB_1000cb80:
      *(undefined1 *)((int)pppppppppppppuVar1 + local_46c) = 0;
    }
  }
  FUN_1000cf33((int)local_420);
  if (local_47c != '\0') {
    *(uint *)(local_488 + 0x350) = *(uint *)(local_488 + 0x350) & 0xfffffffd;
  }
LAB_1000cba8:
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



uint __fastcall FUN_1000cbd3(int param_1)

{
  if (*(int *)(param_1 + 0x404) == 0) {
    return 0x200;
  }
  return *(uint *)(param_1 + 0x400) >> 1;
}



bool __thiscall FUN_1000cbeb(void *this,uint param_1)

{
  uint uVar1;
  undefined4 *puVar2;
  bool bVar3;
  void *local_8;
  
  local_8 = this;
  if (((uint)(0xffffffff / (ulonglong)param_1) & 0xfffffffe) < 2) {
    puVar2 = FUN_1000f661();
    *puVar2 = 0xc;
    bVar3 = false;
  }
  else {
    uVar1 = param_1 * 2;
    if (((*(int *)((int)this + 0x404) == 0) && (uVar1 < 0x401)) ||
       (uVar1 <= *(uint *)((int)this + 0x400))) {
      bVar3 = true;
    }
    else {
      local_8 = (void *)FUN_1000ed9d(uVar1);
      bVar3 = local_8 != (void *)0x0;
      if (bVar3) {
        FUN_1000cf4d((void *)((int)this + 0x404),(int *)&local_8);
        *(uint *)((int)this + 0x400) = uVar1;
      }
      FUN_1000ed63((int)local_8);
    }
  }
  return bVar3;
}



uint __cdecl FUN_1000cc71(undefined4 param_1,undefined4 param_2,char param_3,int param_4)

{
  bool bVar1;
  uint uVar2;
  
  uVar2 = 0;
  if (param_4 != 2) {
    if ((param_4 == 3) || (uVar2 = param_4 - 0xc, uVar2 == 0)) {
      return 1;
    }
    if (param_4 != 0xd) {
      if ((param_3 == 'c') || (param_3 == 's')) {
        bVar1 = true;
      }
      else {
        bVar1 = false;
      }
      return (uint)!bVar1;
    }
  }
  return uVar2 & 0xffffff00;
}



int __fastcall FUN_1000ccb1(int param_1)

{
  int iVar1;
  uint uVar2;
  
  iVar1 = *(int *)(param_1 + 0x404);
  uVar2 = FUN_1000cbd3(param_1);
  if (iVar1 == 0) {
    iVar1 = param_1;
  }
  return uVar2 + iVar1;
}



void __thiscall FUN_1000cccf(void *this,uint param_1,uint param_2,char param_3)

{
  uint uVar1;
  char cVar2;
  int iVar3;
  
  iVar3 = *(int *)((int)this + 0x444);
  if (*(int *)((int)this + 0x444) == 0) {
    iVar3 = (int)this + 0x40;
  }
  uVar1 = FUN_1000cbd3((int)this + 0x40);
  iVar3 = iVar3 + (uVar1 - 1);
  *(int *)((int)this + 0x34) = iVar3;
  while ((0 < *(int *)((int)this + 0x28) || (param_1 != 0))) {
    cVar2 = (char)(param_1 % param_2) + '0';
    *(int *)((int)this + 0x28) = *(int *)((int)this + 0x28) + -1;
    if ('9' < cVar2) {
      cVar2 = cVar2 + ((param_3 == '\0') - 1U & 0xe0) + 0x27;
    }
    **(char **)((int)this + 0x34) = cVar2;
    *(int *)((int)this + 0x34) = *(int *)((int)this + 0x34) + -1;
    param_1 = param_1 / param_2;
  }
  *(int *)((int)this + 0x38) = iVar3 - *(int *)((int)this + 0x34);
  *(int *)((int)this + 0x34) = *(int *)((int)this + 0x34) + 1;
  return;
}



void __thiscall FUN_1000cd44(void *this,longlong param_1,uint param_2,char param_3)

{
  uint uVar1;
  char extraout_CL;
  char cVar2;
  int iVar3;
  
  iVar3 = *(int *)((int)this + 0x444);
  if (*(int *)((int)this + 0x444) == 0) {
    iVar3 = (int)this + 0x40;
  }
  uVar1 = FUN_1000cbd3((int)this + 0x40);
  iVar3 = iVar3 + (uVar1 - 1);
  *(int *)((int)this + 0x34) = iVar3;
  while( true ) {
    if ((*(int *)((int)this + 0x28) < 1) && (param_1 == 0)) break;
    *(int *)((int)this + 0x28) = *(int *)((int)this + 0x28) + -1;
    param_1 = FUN_10018870((uint)param_1,(uint)((ulonglong)param_1 >> 0x20),param_2,0);
    cVar2 = extraout_CL + '0';
    if ('9' < cVar2) {
      cVar2 = cVar2 + ((param_3 == '\0') - 1U & 0xe0) + 0x27;
    }
    **(char **)((int)this + 0x34) = cVar2;
    *(int *)((int)this + 0x34) = *(int *)((int)this + 0x34) + -1;
  }
  *(int *)((int)this + 0x38) = iVar3 - *(int *)((int)this + 0x34);
  *(int *)((int)this + 0x34) = *(int *)((int)this + 0x34) + 1;
  return;
}



void __cdecl FUN_1000cdcc(void *param_1,undefined1 param_2,int param_3,int *param_4)

{
  int iVar1;
  
  iVar1 = 0;
  if (0 < param_3) {
    do {
      FUN_1000dbcc(param_1,param_2,param_4);
      if (*param_4 == -1) {
        return;
      }
      iVar1 = iVar1 + 1;
    } while (iVar1 < param_3);
  }
  return;
}



undefined4 * __fastcall FUN_1000cdf8(undefined4 *param_1)

{
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  param_1[10] = 0;
  *(undefined2 *)(param_1 + 0xc) = 0;
  param_1[0xe] = 0;
  *(undefined1 *)(param_1 + 0xf) = 0;
  param_1[0x110] = 0;
  param_1[0x111] = 0;
  return param_1;
}



undefined4 * __thiscall
FUN_1000ce3f(void *this,undefined4 *param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4
            ,undefined4 param_5,undefined4 param_6)

{
  FUN_1000cdf8(this);
  *(undefined4 *)((int)this + 0x448) = *param_1;
  *(undefined4 *)this = param_2;
  *(undefined4 *)((int)this + 4) = param_3;
  *(undefined4 *)((int)this + 8) = param_5;
  *(undefined4 *)((int)this + 0x10) = param_4;
  *(undefined4 *)((int)this + 0x14) = param_6;
  return this;
}



void * __thiscall
FUN_1000ce7b(void *this,undefined4 *param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4
            ,undefined4 param_5,undefined4 param_6)

{
  undefined4 *puVar1;
  
  FUN_1000ce3f(this,param_1,param_2,param_3,param_4,param_5,param_6);
  *(undefined4 *)((int)this + 0x450) = 0;
  puVar1 = FUN_1000f661();
  *(undefined4 **)((int)this + 0xc) = puVar1;
  return this;
}



int * __thiscall FUN_1000ceb0(void *this,int *param_1)

{
  uint uVar1;
  undefined *puVar2;
  undefined4 *puVar3;
  
  *(undefined1 *)((int)this + 0xc) = 0;
  if (param_1 == (int *)0x0) {
    if (DAT_10023d90 != 0) {
      puVar3 = FUN_1000ff89();
      *(undefined4 **)this = puVar3;
      *(int *)((int)this + 4) = puVar3[0x13];
      *(int *)((int)this + 8) = puVar3[0x12];
      FUN_100100d8((int)puVar3,(int *)((int)this + 4));
      FUN_10010105(*(int *)this,(int *)((int)this + 8));
      uVar1 = *(uint *)(*(int *)this + 0x350);
      if ((uVar1 & 2) != 0) {
        return this;
      }
      *(uint *)(*(int *)this + 0x350) = uVar1 | 2;
      *(undefined1 *)((int)this + 0xc) = 1;
      return this;
    }
    *(undefined **)((int)this + 4) = PTR_PTR_100231f0;
    puVar2 = PTR_DAT_100231f4;
  }
  else {
    *(int *)((int)this + 4) = *param_1;
    puVar2 = (undefined *)param_1[1];
  }
  *(undefined **)((int)this + 8) = puVar2;
  return this;
}



void __fastcall FUN_1000cf33(int param_1)

{
  FUN_1000ed63(*(int *)(param_1 + 0x404));
  *(undefined4 *)(param_1 + 0x404) = 0;
  return;
}



int * __thiscall FUN_1000cf4d(void *this,int *param_1)

{
  FUN_1000ed63(*(int *)this);
  *(undefined4 *)this = 0;
  *(int *)this = *param_1;
  *param_1 = 0;
  return this;
}



void __cdecl FUN_1000cf71(char *param_1,int *param_2)

{
  char cVar1;
  char *pcVar2;
  char *pcVar3;
  
  for (; (*param_1 != '\0' && (*param_1 != *(char *)**(undefined4 **)(*param_2 + 0x88)));
      param_1 = param_1 + 1) {
  }
  if (*param_1 != '\0') {
    do {
      param_1 = param_1 + 1;
      cVar1 = *param_1;
      pcVar2 = param_1;
      if ((cVar1 == '\0') || (cVar1 == 'e')) break;
    } while (cVar1 != 'E');
    do {
      pcVar3 = pcVar2;
      pcVar2 = pcVar3 + -1;
    } while (*pcVar2 == '0');
    if (*pcVar2 == *(char *)**(undefined4 **)(*param_2 + 0x88)) {
      pcVar2 = pcVar3 + -2;
    }
    do {
      cVar1 = *param_1;
      pcVar2 = pcVar2 + 1;
      param_1 = param_1 + 1;
      *pcVar2 = cVar1;
    } while (cVar1 != '\0');
  }
  return;
}



byte FUN_1000cfc8(char param_1,int param_2)

{
  uint uVar1;
  
  if ((byte)(param_1 - 0x20U) < 0x5b) {
    uVar1 = (byte)(&DAT_1001bac8)[param_1] & 0xf;
  }
  else {
    uVar1 = 0;
  }
  return (byte)(&DAT_1001bae8)[uVar1 * 8 + param_2] >> 4;
}



void __cdecl FUN_1000cffa(byte *param_1,int *param_2)

{
  byte bVar1;
  uint uVar2;
  byte bVar3;
  bool bVar4;
  
  uVar2 = FUN_1000f5b8((int)(char)*param_1);
  bVar4 = uVar2 == 0x65;
  while (!bVar4) {
    param_1 = param_1 + 1;
    uVar2 = FUN_1000f40a((uint)*param_1);
    bVar4 = uVar2 == 0;
  }
  uVar2 = FUN_1000f5b8((int)(char)*param_1);
  if (uVar2 == 0x78) {
    param_1 = param_1 + 2;
  }
  bVar3 = *param_1;
  *param_1 = *(byte *)**(undefined4 **)(*param_2 + 0x88);
  do {
    param_1 = param_1 + 1;
    bVar1 = *param_1;
    *param_1 = bVar3;
    bVar3 = bVar1;
  } while (*param_1 != 0);
  return;
}



uint __thiscall FUN_1000d056(void *this,undefined4 *param_1)

{
  int *piVar1;
  int iVar2;
  undefined4 uVar3;
  uint uVar4;
  int *piVar5;
  int *local_8;
  
  piVar1 = *(int **)((int)this + 0xc);
  iVar2 = *piVar1;
  *piVar1 = 0;
  local_8 = (int *)0x0;
  uVar3 = FUN_1000f68f(*(int *)((int)this + 0x10) + -1,&local_8,10);
  *param_1 = uVar3;
  piVar5 = *(int **)((int)this + 0xc);
  if ((**(int **)((int)this + 0xc) == 0x22) ||
     (piVar5 = local_8, local_8 < *(int **)((int)this + 0x10))) {
    uVar4 = (uint)piVar5 & 0xffffff00;
  }
  else {
    *(int **)((int)this + 0x10) = local_8;
    uVar4 = CONCAT31((int3)((uint)local_8 >> 8),1);
  }
  if ((*piVar1 == 0) && (iVar2 != 0)) {
    *piVar1 = iVar2;
  }
  return uVar4;
}



uint __fastcall FUN_1000d0b2(uint *param_1)

{
  byte bVar1;
  char cVar2;
  undefined4 uVar3;
  undefined4 *puVar4;
  uint uVar5;
  undefined3 extraout_var;
  
  uVar3 = FUN_1000dbb1((int *)(param_1 + 0x112));
  if ((char)uVar3 == '\0') {
    return 0xffffffff;
  }
  if (param_1[4] == 0) {
LAB_1000d0d7:
    puVar4 = FUN_1000f661();
    *puVar4 = 0x16;
    FUN_1000f38f();
switchD_1000d122_default:
    uVar5 = 0xffffffff;
  }
  else {
LAB_1000d192:
    param_1[0x114] = param_1[0x114] + 1;
    if (param_1[0x114] != 2) {
      param_1[0xe] = 0;
      param_1[7] = 0;
LAB_1000d17f:
      cVar2 = *(char *)param_1[4];
      *(char *)((int)param_1 + 0x31) = cVar2;
      if (cVar2 != '\0') {
        param_1[4] = param_1[4] + 1;
        if ((int)param_1[6] < 0) goto LAB_1000d192;
        bVar1 = FUN_1000cfc8(*(char *)((int)param_1 + 0x31),param_1[7]);
        uVar5 = CONCAT31(extraout_var,bVar1);
        param_1[7] = uVar5;
        if (uVar5 == 8) goto LAB_1000d0d7;
        switch(uVar5) {
        case 0:
          uVar3 = FUN_1000d20b((int)param_1);
          cVar2 = (char)uVar3;
          break;
        case 1:
          param_1[10] = 0xffffffff;
          param_1[9] = 0;
          *(undefined1 *)(param_1 + 0xc) = 0;
          param_1[8] = 0;
          param_1[0xb] = 0;
          *(undefined1 *)(param_1 + 0xf) = 0;
          goto LAB_1000d17f;
        case 2:
          uVar3 = FUN_1000d1ce((int)param_1);
          cVar2 = (char)uVar3;
          break;
        case 3:
          uVar3 = FUN_1000d675(param_1);
          cVar2 = (char)uVar3;
          break;
        case 4:
          goto switchD_1000d122_caseD_4;
        case 5:
          uVar3 = FUN_1000d2b5(param_1);
          cVar2 = (char)uVar3;
          break;
        case 6:
          uVar5 = FUN_1000d2dd(param_1);
          cVar2 = (char)uVar5;
          break;
        case 7:
          uVar3 = FUN_1000d446(param_1);
          cVar2 = (char)uVar3;
          break;
        default:
          goto switchD_1000d122_default;
        }
        if (cVar2 == '\0') goto switchD_1000d122_default;
        goto LAB_1000d17f;
      }
      param_1[4] = param_1[4] + 1;
      goto LAB_1000d192;
    }
    uVar5 = param_1[6];
  }
  return uVar5;
switchD_1000d122_caseD_4:
  param_1[10] = 0;
  goto LAB_1000d17f;
}



undefined4 __fastcall FUN_1000d1ce(int param_1)

{
  int iVar1;
  
  iVar1 = (int)*(char *)(param_1 + 0x31);
  if (iVar1 == 0x20) {
    *(uint *)(param_1 + 0x20) = *(uint *)(param_1 + 0x20) | 2;
    iVar1 = 0;
  }
  else if (iVar1 == 0x23) {
    *(uint *)(param_1 + 0x20) = *(uint *)(param_1 + 0x20) | 0x20;
    iVar1 = 0;
  }
  else if (iVar1 == 0x2b) {
    *(uint *)(param_1 + 0x20) = *(uint *)(param_1 + 0x20) | 1;
    iVar1 = 0;
  }
  else if (iVar1 == 0x2d) {
    *(uint *)(param_1 + 0x20) = *(uint *)(param_1 + 0x20) | 4;
    iVar1 = 0;
  }
  else {
    iVar1 = iVar1 + -0x30;
    if (iVar1 == 0) {
      *(uint *)(param_1 + 0x20) = *(uint *)(param_1 + 0x20) | 8;
    }
  }
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



uint __fastcall FUN_1000d20b(int param_1)

{
  uint uVar1;
  undefined4 *puVar2;
  
  uVar1 = FUN_1000d22a(param_1);
  if ((char)uVar1 == '\0') {
    puVar2 = FUN_1000f661();
    *puVar2 = 0x16;
    uVar1 = FUN_1000f38f();
    return uVar1 & 0xffffff00;
  }
  return CONCAT31((int3)(uVar1 >> 8),1);
}



uint __fastcall FUN_1000d22a(int param_1)

{
  uint uVar1;
  undefined4 uVar2;
  
  uVar1 = FUN_1000d254(param_1);
  if ((char)uVar1 == '\0') {
    return uVar1;
  }
  uVar2 = FUN_1000dbcc((void *)(param_1 + 0x448),*(undefined1 *)(param_1 + 0x31),
                       (int *)(param_1 + 0x18));
  return CONCAT31((int3)((uint)uVar2 >> 8),1);
}



uint __fastcall FUN_1000d254(int param_1)

{
  undefined4 *puVar1;
  uint uVar2;
  undefined1 *puVar3;
  
  *(undefined1 *)(param_1 + 0x3c) = 0;
  puVar3 = *(undefined1 **)**(undefined4 **)(param_1 + 8);
  if ((*(ushort *)(puVar3 + (uint)*(byte *)(param_1 + 0x31) * 2) & 0x8000) != 0) {
    FUN_1000dbcc((void *)(param_1 + 0x448),*(byte *)(param_1 + 0x31),(int *)(param_1 + 0x18));
    *(undefined1 *)(param_1 + 0x31) = **(undefined1 **)(param_1 + 0x10);
    puVar3 = *(undefined1 **)(param_1 + 0x10) + 1;
    *(undefined1 **)(param_1 + 0x10) = puVar3;
    if (*(char *)(param_1 + 0x31) == '\0') {
      puVar1 = FUN_1000f661();
      *puVar1 = 0x16;
      uVar2 = FUN_1000f38f();
      return uVar2 & 0xffffff00;
    }
  }
  return CONCAT31((int3)((uint)puVar3 >> 8),1);
}



undefined4 __fastcall FUN_1000d2b5(void *param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  if (*(char *)((int)param_1 + 0x31) != '*') {
    uVar2 = FUN_1000d056(param_1,(undefined4 *)((int)param_1 + 0x28));
    return uVar2;
  }
  *(int *)((int)param_1 + 0x14) = *(int *)((int)param_1 + 0x14) + 4;
  iVar1 = *(int *)(*(int *)((int)param_1 + 0x14) + -4);
  *(int *)((int)param_1 + 0x28) = iVar1;
  if (iVar1 < 0) {
    *(undefined4 *)((int)param_1 + 0x28) = 0xffffffff;
  }
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



uint __fastcall FUN_1000d2dd(uint *param_1)

{
  char cVar1;
  char cVar2;
  char *pcVar3;
  char *pcVar4;
  uint uVar5;
  undefined4 *puVar6;
  
  cVar1 = *(char *)((int)param_1 + 0x31);
  if (cVar1 == 'F') {
    pcVar4 = (char *)(*param_1 & 8);
    if (pcVar4 == (char *)0x0) {
      param_1[7] = 7;
      uVar5 = FUN_1000d446(param_1);
      return uVar5;
    }
  }
  else if (cVar1 == 'N') {
    pcVar4 = (char *)(*param_1 & 8);
    if (pcVar4 == (char *)0x0) {
      param_1[7] = 8;
LAB_1000d315:
      puVar6 = FUN_1000f661();
      *puVar6 = 0x16;
      uVar5 = FUN_1000f38f();
      return uVar5 & 0xffffff00;
    }
  }
  else {
    if (param_1[0xb] != 0) goto LAB_1000d315;
    pcVar4 = (char *)(int)cVar1;
    if ((int)pcVar4 < 0x6b) {
      if (pcVar4 == (char *)0x6a) {
        param_1[0xb] = 5;
      }
      else if (pcVar4 == (char *)0x49) {
        pcVar3 = (char *)param_1[4];
        cVar2 = *pcVar3;
        pcVar4 = (char *)CONCAT31(cVar1 >> 7,cVar2);
        if ((cVar2 == '3') && (pcVar3[1] == '2')) {
          pcVar4 = pcVar3 + 2;
          param_1[0xb] = 10;
          param_1[4] = (uint)pcVar4;
        }
        else if ((cVar2 == '6') && (pcVar3[1] == '4')) {
          pcVar4 = pcVar3 + 2;
          param_1[0xb] = 0xb;
          param_1[4] = (uint)pcVar4;
        }
        else if ((((cVar2 == 'd') || (cVar2 == 'i')) || (cVar2 == 'o')) ||
                (((cVar2 == 'u' || (cVar2 == 'x')) || (cVar2 == 'X')))) {
          param_1[0xb] = 9;
        }
      }
      else if (pcVar4 == (char *)0x4c) {
        param_1[0xb] = 8;
      }
      else if (pcVar4 == (char *)0x54) {
        param_1[0xb] = 0xd;
      }
      else if (pcVar4 == (char *)0x68) {
        pcVar4 = (char *)param_1[4];
        if (*pcVar4 == 'h') {
          pcVar4 = pcVar4 + 1;
          param_1[0xb] = 1;
          param_1[4] = (uint)pcVar4;
        }
        else {
          param_1[0xb] = 2;
        }
      }
    }
    else if (pcVar4 == (char *)0x6c) {
      pcVar4 = (char *)param_1[4];
      if (*pcVar4 == 'l') {
        pcVar4 = pcVar4 + 1;
        param_1[0xb] = 4;
        param_1[4] = (uint)pcVar4;
      }
      else {
        param_1[0xb] = 3;
      }
    }
    else if (pcVar4 == (char *)0x74) {
      param_1[0xb] = 7;
    }
    else if (pcVar4 == (char *)0x77) {
      param_1[0xb] = 0xc;
    }
    else if (pcVar4 == (char *)0x7a) {
      param_1[0xb] = 6;
    }
  }
  return CONCAT31((int3)((uint)pcVar4 >> 8),1);
}



uint __fastcall FUN_1000d446(uint *param_1)

{
  uint *puVar1;
  bool bVar2;
  uint uVar3;
  uint uVar4;
  int iVar5;
  uint uVar6;
  char cVar7;
  undefined4 local_8;
  
  uVar4 = 1;
  uVar3 = (uint)*(char *)((int)param_1 + 0x31);
  local_8 = param_1;
  if ((int)uVar3 < 0x65) {
    if (uVar3 == 100) {
LAB_1000d4f7:
      param_1[8] = param_1[8] | 0x10;
LAB_1000d4fb:
      cVar7 = '\0';
      uVar3 = 10;
LAB_1000d4fe:
      uVar3 = FUN_1000d949(param_1,uVar3,cVar7);
    }
    else if ((int)uVar3 < 0x59) {
      if (uVar3 == 0x58) {
        cVar7 = '\x01';
LAB_1000d4a3:
        uVar3 = 0x10;
        goto LAB_1000d4fe;
      }
      if (uVar3 != 0x41) {
        if (uVar3 == 0x43) goto LAB_1000d4b7;
        if ((int)uVar3 < 0x45) goto LAB_1000d49b;
        if (0x47 < (int)uVar3) {
          if (uVar3 != 0x53) goto LAB_1000d49b;
          goto LAB_1000d48c;
        }
      }
LAB_1000d507:
      uVar3 = FUN_1000d75f(param_1);
    }
    else if (uVar3 == 0x5a) {
      uVar3 = FUN_1000d6fc(param_1);
    }
    else {
      if (uVar3 == 0x61) goto LAB_1000d507;
      uVar3 = uVar3 - 99;
      if (uVar3 != 0) goto LAB_1000d49b;
LAB_1000d4b7:
      uVar3 = FUN_1000d8b9(param_1);
    }
  }
  else if ((int)uVar3 < 0x71) {
    if (uVar3 == 0x70) {
      uVar3 = FUN_1000db26(param_1);
    }
    else {
      if ((int)uVar3 < 0x68) goto LAB_1000d507;
      if (uVar3 == 0x69) goto LAB_1000d4f7;
      if (uVar3 == 0x6e) {
        uVar3 = FUN_1000da93((int)param_1);
      }
      else {
        if (uVar3 != 0x6f) goto LAB_1000d49b;
        uVar3 = FUN_1000db07(param_1);
      }
    }
  }
  else {
    if (uVar3 != 0x73) {
      if (uVar3 != 0x75) {
        uVar3 = uVar3 - 0x78;
        if (uVar3 != 0) goto LAB_1000d49b;
        cVar7 = '\0';
        goto LAB_1000d4a3;
      }
      goto LAB_1000d4fb;
    }
LAB_1000d48c:
    uVar3 = FUN_1000db3e(param_1);
  }
  if ((char)uVar3 != '\0') {
    if ((char)param_1[0xc] == '\0') {
      uVar3 = param_1[8];
      local_8 = (uint *)((uint)local_8 & 0xff000000);
      uVar6 = 0;
      if ((uVar3 >> 4 & 1) != 0) {
        uVar6 = uVar4;
        if ((uVar3 >> 6 & 1) == 0) {
          if ((uVar3 & 1) == 0) {
            uVar6 = 0;
            if ((uVar3 >> 1 & 1) != 0) {
              local_8 = (uint *)CONCAT31(local_8._1_3_,0x20);
              uVar6 = uVar4;
            }
          }
          else {
            local_8 = (uint *)CONCAT31(local_8._1_3_,0x2b);
          }
        }
        else {
          local_8 = (uint *)CONCAT31(local_8._1_3_,0x2d);
        }
      }
      cVar7 = *(char *)((int)param_1 + 0x31);
      if (((cVar7 != 'x') && (cVar7 != 'X')) || ((uVar3 >> 5 & 1) == 0)) {
        uVar4 = 0;
      }
      if ((cVar7 == 'a') || (cVar7 == 'A')) {
        bVar2 = true;
      }
      else {
        bVar2 = false;
      }
      if (((char)uVar4 != '\0') || (bVar2)) {
        *(undefined1 *)((int)&local_8 + uVar6) = 0x30;
        if ((cVar7 == 'X') || (cVar7 == 'A')) {
          bVar2 = true;
        }
        else {
          bVar2 = false;
        }
        *(byte *)((int)&local_8 + uVar6 + 1) = (!bVar2 - 1U & 0xe0) + 0x78;
        uVar6 = uVar6 + 2;
      }
      iVar5 = (param_1[9] - param_1[0xe]) - uVar6;
      if ((uVar3 & 0xc) == 0) {
        FUN_1000cdcc(param_1 + 0x112,0x20,iVar5,(int *)(param_1 + 6));
      }
      FUN_1000dcb5(param_1 + 0x112,&local_8,uVar6,(int *)(param_1 + 6),(int *)param_1[3]);
      puVar1 = param_1 + 6;
      if (((param_1[8] >> 3 & 1) != 0) && ((param_1[8] >> 2 & 1) == 0)) {
        FUN_1000cdcc(param_1 + 0x112,0x30,iVar5,(int *)puVar1);
      }
      uVar3 = FUN_1000dc0e((int)param_1);
      if ((-1 < (int)*puVar1) && (uVar3 = param_1[8] >> 2, (uVar3 & 1) != 0)) {
        uVar3 = FUN_1000cdcc(param_1 + 0x112,0x20,iVar5,(int *)puVar1);
      }
      return CONCAT31((int3)(uVar3 >> 8),1);
    }
    return CONCAT31((int3)(uVar3 >> 8),1);
  }
LAB_1000d49b:
  return uVar3 & 0xffffff00;
}



undefined4 __fastcall FUN_1000d675(void *param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  if (*(char *)((int)param_1 + 0x31) != '*') {
    uVar2 = FUN_1000d056(param_1,(undefined4 *)((int)param_1 + 0x24));
    return uVar2;
  }
  *(int *)((int)param_1 + 0x14) = *(int *)((int)param_1 + 0x14) + 4;
  iVar1 = *(int *)(*(int *)((int)param_1 + 0x14) + -4);
  *(int *)((int)param_1 + 0x24) = iVar1;
  if (iVar1 < 0) {
    *(uint *)((int)param_1 + 0x20) = *(uint *)((int)param_1 + 0x20) | 4;
    *(int *)((int)param_1 + 0x24) = -*(int *)((int)param_1 + 0x24);
  }
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



undefined4 __cdecl FUN_1000d6a0(undefined4 param_1)

{
  undefined4 uStack_8;
  
  switch(param_1) {
  case 0:
  case 3:
  case 6:
  case 7:
  case 9:
  case 10:
    uStack_8 = 4;
    break;
  case 1:
    return 1;
  case 2:
    uStack_8 = 2;
    break;
  case 4:
  case 5:
  case 0xb:
    uStack_8 = 8;
    break;
  default:
    return 0;
  }
  return uStack_8;
}



undefined4 __fastcall FUN_1000d6fc(undefined4 *param_1)

{
  ushort *puVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  
  param_1[5] = param_1[5] + 4;
  uVar4 = param_1[5];
  puVar1 = *(ushort **)(uVar4 - 4);
  if ((puVar1 == (ushort *)0x0) || (iVar2 = *(int *)(puVar1 + 2), iVar2 == 0)) {
    param_1[0xd] = "(null)";
    param_1[0xe] = 6;
  }
  else {
    uVar3 = FUN_1000cc71(*param_1,param_1[1],*(char *)((int)param_1 + 0x31),param_1[0xb]);
    param_1[0xd] = iVar2;
    uVar4 = (uint)*puVar1;
    if ((char)uVar3 != '\0') {
      uVar4 = (uint)(*puVar1 >> 1);
      param_1[0xe] = uVar4;
      *(undefined1 *)(param_1 + 0xf) = 1;
      goto LAB_1000d759;
    }
    param_1[0xe] = uVar4;
  }
  *(undefined1 *)(param_1 + 0xf) = 0;
LAB_1000d759:
  return CONCAT31((int3)(uVar4 >> 8),1);
}



undefined4 __fastcall FUN_1000d75f(uint *param_1)

{
  undefined1 (*this) [16];
  char *pcVar1;
  char cVar2;
  bool bVar3;
  uint uVar4;
  undefined1 (*pauVar5) [16];
  int iVar6;
  char *pcVar7;
  undefined1 *puVar8;
  char *pcVar9;
  undefined1 *puVar10;
  uint uVar11;
  uint uVar12;
  int *piVar13;
  uint *local_c;
  uint *local_8;
  
  param_1[8] = param_1[8] | 0x10;
  if ((int)param_1[10] < 0) {
    if ((*(char *)((int)param_1 + 0x31) == 'a') || (*(char *)((int)param_1 + 0x31) == 'A')) {
      param_1[10] = 0xd;
    }
    else {
      param_1[10] = 6;
    }
  }
  else if ((param_1[10] == 0) &&
          ((*(char *)((int)param_1 + 0x31) == 'g' || (*(char *)((int)param_1 + 0x31) == 'G')))) {
    param_1[10] = 1;
  }
  this = (undefined1 (*) [16])(param_1 + 0x10);
  local_c = param_1;
  local_8 = param_1;
  bVar3 = FUN_1000cbeb(this,param_1[10] + 0x15d);
  if (!bVar3) {
    uVar4 = FUN_1000cbd3((int)this);
    param_1[10] = uVar4 - 0x15d;
  }
  pauVar5 = (undefined1 (*) [16])param_1[0x111];
  if ((undefined1 (*) [16])param_1[0x111] == (undefined1 (*) [16])0x0) {
    pauVar5 = this;
  }
  param_1[0xd] = (uint)pauVar5;
  param_1[5] = param_1[5] + 8;
  local_c = *(uint **)(param_1[5] - 8);
  local_8 = *(uint **)(param_1[5] - 4);
  uVar4 = FUN_1000cbd3((int)this);
  pauVar5 = (undefined1 (*) [16])param_1[0x111];
  if ((undefined1 (*) [16])param_1[0x111] == (undefined1 (*) [16])0x0) {
    pauVar5 = this;
  }
  piVar13 = (int *)param_1[2];
  iVar6 = (int)*(char *)((int)param_1 + 0x31);
  uVar12 = param_1[1];
  uVar11 = *param_1;
  puVar10 = (undefined1 *)param_1[10];
  pcVar7 = (char *)FUN_1000ccb1((int)this);
  puVar8 = (undefined1 *)FUN_1000cbd3((int)this);
  FUN_100109fd((int *)&local_c,pauVar5,puVar8,pcVar7,uVar4,iVar6,puVar10,uVar11,uVar12,piVar13);
  if (((param_1[8] >> 5 & 1) != 0) && (param_1[10] == 0)) {
    FUN_1000cffa((byte *)param_1[0xd],(int *)param_1[2]);
  }
  if (((*(char *)((int)param_1 + 0x31) == 'g') || (*(char *)((int)param_1 + 0x31) == 'G')) &&
     ((param_1[8] >> 5 & 1) == 0)) {
    FUN_1000cf71((char *)param_1[0xd],(int *)param_1[2]);
  }
  pcVar7 = (char *)param_1[0xd];
  if (*pcVar7 == '-') {
    param_1[8] = param_1[8] | 0x40;
    pcVar7 = pcVar7 + 1;
    param_1[0xd] = (uint)pcVar7;
  }
  pcVar9 = (char *)param_1[0xd];
  cVar2 = *pcVar9;
  if (((cVar2 == 'i') || (cVar2 == 'I')) || ((cVar2 == 'n' || (cVar2 == 'N')))) {
    *(undefined1 *)((int)param_1 + 0x31) = 0x73;
  }
  pcVar1 = pcVar9 + 1;
  do {
    cVar2 = *pcVar9;
    pcVar9 = pcVar9 + 1;
  } while (cVar2 != '\0');
  param_1[0xe] = (int)pcVar9 - (int)pcVar1;
  return CONCAT31((int3)((uint)pcVar7 >> 8),1);
}



undefined4 __fastcall FUN_1000d8b9(undefined4 *param_1)

{
  uint uVar1;
  undefined1 *puVar2;
  int iVar3;
  int *piVar4;
  int *piVar5;
  ushort uVar6;
  
  uVar1 = FUN_1000cc71(*param_1,param_1[1],*(char *)((int)param_1 + 0x31),param_1[0xb]);
  piVar5 = param_1 + 0x10;
  if ((char)uVar1 == '\0') {
    piVar4 = (int *)param_1[0x111];
    if ((int *)param_1[0x111] == (int *)0x0) {
      piVar4 = piVar5;
    }
    param_1[5] = param_1[5] + 4;
    *(undefined1 *)piVar4 = *(undefined1 *)(param_1[5] + -4);
    param_1[0xe] = 1;
  }
  else {
    param_1[5] = param_1[5] + 4;
    uVar6 = *(ushort *)(param_1[5] + -4);
    piVar4 = (int *)param_1[0x111];
    if ((int *)param_1[0x111] == (int *)0x0) {
      piVar4 = piVar5;
    }
    puVar2 = (undefined1 *)FUN_1000cbd3((int)piVar5);
    iVar3 = FUN_1000f8f0(param_1 + 0xe,piVar4,puVar2,uVar6);
    if (iVar3 != 0) {
      *(undefined1 *)(param_1 + 0xc) = 1;
    }
  }
  piVar4 = (int *)param_1[0x111];
  if (piVar4 != (int *)0x0) {
    piVar5 = piVar4;
  }
  param_1[0xd] = piVar5;
  return CONCAT31((int3)((uint)piVar4 >> 8),1);
}



uint __thiscall FUN_1000d949(void *this,uint param_1,char param_2)

{
  int iVar1;
  undefined4 *puVar2;
  uint uVar3;
  char *pcVar4;
  int iVar5;
  bool bVar6;
  
  iVar1 = FUN_1000d6a0(*(undefined4 *)((int)this + 0x2c));
  if (iVar1 == 1) {
    *(int *)((int)this + 0x14) = *(int *)((int)this + 0x14) + 4;
    if ((*(uint *)((int)this + 0x20) >> 4 & 1) == 0) {
      uVar3 = (uint)*(byte *)(*(int *)((int)this + 0x14) + -4);
    }
    else {
      uVar3 = (uint)*(char *)(*(int *)((int)this + 0x14) + -4);
    }
  }
  else if (iVar1 == 2) {
    *(int *)((int)this + 0x14) = *(int *)((int)this + 0x14) + 4;
    if ((*(uint *)((int)this + 0x20) >> 4 & 1) == 0) {
      uVar3 = (uint)*(ushort *)(*(int *)((int)this + 0x14) + -4);
    }
    else {
      uVar3 = (uint)*(short *)(*(int *)((int)this + 0x14) + -4);
    }
  }
  else {
    if (iVar1 != 4) {
      if (iVar1 != 8) {
        puVar2 = FUN_1000f661();
        *puVar2 = 0x16;
        uVar3 = FUN_1000f38f();
        return uVar3 & 0xffffff00;
      }
      *(int *)((int)this + 0x14) = *(int *)((int)this + 0x14) + 8;
      uVar3 = *(uint *)(*(int *)((int)this + 0x14) + -8);
      iVar5 = *(int *)(*(int *)((int)this + 0x14) + -4);
      goto LAB_1000d9fa;
    }
    *(int *)((int)this + 0x14) = *(int *)((int)this + 0x14) + 4;
    if ((*(uint *)((int)this + 0x20) >> 4 & 1) == 0) {
      uVar3 = *(uint *)(*(int *)((int)this + 0x14) + -4);
      iVar5 = 0;
      goto LAB_1000d9fa;
    }
    uVar3 = *(uint *)(*(int *)((int)this + 0x14) + -4);
  }
  iVar5 = (int)uVar3 >> 0x1f;
LAB_1000d9fa:
  if ((((*(uint *)((int)this + 0x20) >> 4 & 1) != 0) && (iVar5 < 1)) && (iVar5 < 0)) {
    bVar6 = uVar3 != 0;
    uVar3 = -uVar3;
    iVar5 = -(iVar5 + (uint)bVar6);
    *(uint *)((int)this + 0x20) = *(uint *)((int)this + 0x20) | 0x40;
  }
  if (*(int *)((int)this + 0x28) < 0) {
    *(undefined4 *)((int)this + 0x28) = 1;
  }
  else {
    *(uint *)((int)this + 0x20) = *(uint *)((int)this + 0x20) & 0xfffffff7;
    if (0x200 < *(int *)((int)this + 0x28)) {
      *(undefined4 *)((int)this + 0x28) = 0x200;
    }
  }
  if (uVar3 == 0 && iVar5 == 0) {
    *(uint *)((int)this + 0x20) = *(uint *)((int)this + 0x20) & 0xffffffdf;
  }
  if (iVar1 == 8) {
    FUN_1000cd44(this,CONCAT44(iVar5,uVar3),param_1,param_2);
  }
  else {
    FUN_1000cccf(this,uVar3,param_1,param_2);
  }
  pcVar4 = (char *)(*(uint *)((int)this + 0x20) >> 7);
  if ((((uint)pcVar4 & 1) != 0) &&
     ((*(int *)((int)this + 0x38) == 0 || (pcVar4 = *(char **)((int)this + 0x34), *pcVar4 != '0'))))
  {
    *(int *)((int)this + 0x34) = *(int *)((int)this + 0x34) + -1;
    **(undefined1 **)((int)this + 0x34) = 0x30;
    *(int *)((int)this + 0x38) = *(int *)((int)this + 0x38) + 1;
  }
  return CONCAT31((int3)((uint)pcVar4 >> 8),1);
}



uint __fastcall FUN_1000da93(int param_1)

{
  uint *puVar1;
  bool bVar2;
  undefined3 extraout_var;
  undefined4 *puVar3;
  uint uVar4;
  int iVar5;
  
  *(int *)(param_1 + 0x14) = *(int *)(param_1 + 0x14) + 4;
  puVar1 = *(uint **)(*(int *)(param_1 + 0x14) + -4);
  bVar2 = FUN_10010ca9();
  if (CONCAT31(extraout_var,bVar2) == 0) {
LAB_1000daac:
    puVar3 = FUN_1000f661();
    *puVar3 = 0x16;
    uVar4 = FUN_1000f38f();
    uVar4 = uVar4 & 0xffffff00;
  }
  else {
    iVar5 = FUN_1000d6a0(*(undefined4 *)(param_1 + 0x2c));
    if (iVar5 == 1) {
      uVar4 = 0;
      *(undefined1 *)puVar1 = *(undefined1 *)(param_1 + 0x18);
    }
    else if (iVar5 == 2) {
      uVar4 = (uint)*(ushort *)(param_1 + 0x18);
      *(ushort *)puVar1 = *(ushort *)(param_1 + 0x18);
    }
    else if (iVar5 == 4) {
      uVar4 = *(uint *)(param_1 + 0x18);
      *puVar1 = uVar4;
    }
    else {
      if (iVar5 != 8) goto LAB_1000daac;
      uVar4 = *(uint *)(param_1 + 0x18);
      *puVar1 = uVar4;
      puVar1[1] = (int)uVar4 >> 0x1f;
    }
    *(undefined1 *)(param_1 + 0x30) = 1;
    uVar4 = CONCAT31((int3)(uVar4 >> 8),1);
  }
  return uVar4;
}



void __fastcall FUN_1000db07(void *param_1)

{
  if ((*(uint *)((int)param_1 + 0x20) >> 5 & 1) != 0) {
    *(uint *)((int)param_1 + 0x20) = *(uint *)((int)param_1 + 0x20) | 0x80;
  }
  FUN_1000d949(param_1,8,'\0');
  return;
}



void __fastcall FUN_1000db26(void *param_1)

{
  *(undefined4 *)((int)param_1 + 0x28) = 8;
  *(undefined4 *)((int)param_1 + 0x2c) = 10;
  FUN_1000d949(param_1,0x10,'\x01');
  return;
}



undefined4 __fastcall FUN_1000db3e(undefined4 *param_1)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  
  param_1[5] = param_1[5] + 4;
  uVar3 = param_1[10];
  iVar1 = *(int *)(param_1[5] + -4);
  param_1[0xd] = iVar1;
  if (uVar3 == 0xffffffff) {
    uVar3 = 0x7fffffff;
  }
  uVar2 = FUN_1000cc71(*param_1,param_1[1],*(char *)((int)param_1 + 0x31),param_1[0xb]);
  if ((char)uVar2 == '\0') {
    if (iVar1 == 0) {
      param_1[0xd] = "(null)";
    }
    uVar3 = FUN_1000f90d((char *)param_1[0xd],uVar3);
  }
  else {
    if (iVar1 == 0) {
      param_1[0xd] = L"(null)";
    }
    *(undefined1 *)(param_1 + 0xf) = 1;
    uVar3 = FUN_1000fa34((short *)param_1[0xd],uVar3);
  }
  param_1[0xe] = uVar3;
  return CONCAT31((int3)(uVar3 >> 8),1);
}



uint __fastcall FUN_1000dbb1(int *param_1)

{
  undefined4 in_EAX;
  undefined4 *puVar1;
  uint uVar2;
  
  if (*param_1 == 0) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    uVar2 = FUN_1000f38f();
    return uVar2 & 0xffffff00;
  }
  return CONCAT31((int3)((uint)in_EAX >> 8),1);
}



undefined4 __thiscall FUN_1000dbcc(void *this,undefined1 param_1,int *param_2)

{
  int iVar1;
  int *piVar2;
  undefined4 uVar3;
  
  iVar1 = *(int *)this;
  if (*(int *)(iVar1 + 8) == *(int *)(iVar1 + 4)) {
    if (*(char *)(iVar1 + 0xc) == '\0') {
      *param_2 = -1;
    }
    else {
      *param_2 = *param_2 + 1;
    }
    uVar3 = CONCAT31((int3)((uint)*(int *)this >> 8),*(undefined1 *)(*(int *)this + 0xc));
  }
  else {
    *param_2 = *param_2 + 1;
    *(int *)(*(int *)this + 8) = *(int *)(*(int *)this + 8) + 1;
    *(undefined1 *)**(undefined4 **)this = param_1;
    piVar2 = *(int **)this;
    *piVar2 = *piVar2 + 1;
    uVar3 = CONCAT31((int3)((uint)piVar2 >> 8),1);
  }
  return uVar3;
}



void __fastcall FUN_1000dc0e(int param_1)

{
  ushort uVar1;
  int iVar2;
  int iVar3;
  ushort *puVar4;
  uint local_14;
  uint local_10 [2];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  if ((*(char *)(param_1 + 0x3c) == '\0') || (*(int *)(param_1 + 0x38) < 1)) {
    FUN_1000dcb5((void *)(param_1 + 0x448),*(uint **)(param_1 + 0x34),*(uint *)(param_1 + 0x38),
                 (int *)(param_1 + 0x18),*(int **)(param_1 + 0xc));
  }
  else {
    puVar4 = *(ushort **)(param_1 + 0x34);
    iVar3 = 0;
    if (*(int *)(param_1 + 0x38) != 0) {
      do {
        uVar1 = *puVar4;
        puVar4 = puVar4 + 1;
        local_14 = 0;
        iVar2 = FUN_1000f8f0((int *)&local_14,(int *)local_10,(undefined1 *)0x6,uVar1);
        if ((iVar2 != 0) || (local_14 == 0)) {
          *(undefined4 *)(param_1 + 0x18) = 0xffffffff;
          break;
        }
        FUN_1000dcb5((void *)(param_1 + 0x448),local_10,local_14,(int *)(param_1 + 0x18),
                     *(int **)(param_1 + 0xc));
        iVar3 = iVar3 + 1;
      } while (iVar3 != *(int *)(param_1 + 0x38));
    }
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void __thiscall FUN_1000dcb5(void *this,uint *param_1,uint param_2,int *param_3,int *param_4)

{
  int iVar1;
  undefined4 *puVar2;
  uint uVar3;
  
  iVar1 = *param_4;
  *param_4 = 0;
  puVar2 = *(undefined4 **)this;
  if (puVar2[2] == puVar2[1]) {
    if (*(char *)(puVar2 + 3) == '\0') {
      *param_3 = -1;
    }
    else {
      *param_3 = *param_3 + param_2;
    }
  }
  else {
    uVar3 = puVar2[1] - puVar2[2];
    if (param_2 <= uVar3) {
      uVar3 = param_2;
    }
    FUN_10018bf0((uint *)*puVar2,param_1,uVar3);
    **(int **)this = **(int **)this + uVar3;
    *(int *)(*(int *)this + 8) = *(int *)(*(int *)this + 8) + uVar3;
    if (*(char *)(*(int *)this + 0xc) == '\0') {
      if (uVar3 == param_2) {
        *param_3 = *param_3 + uVar3;
      }
      else {
        *param_3 = -1;
      }
    }
    else {
      *param_3 = *param_3 + param_2;
    }
  }
  if ((*param_4 == 0) && (iVar1 != 0)) {
    *param_4 = iVar1;
  }
  return;
}



void __cdecl
FUN_1000dd48(uint param_1,undefined4 param_2,undefined4 *******param_3,int param_4,int param_5,
            int *param_6,undefined4 param_7)

{
  FUN_1000ca57(param_1,param_2,param_3,param_4,param_5,param_6,param_7);
  return;
}



void __cdecl FUN_1000dd6c(undefined4 *param_1,undefined4 *param_2)

{
  code *pcVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  
  uVar2 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  uVar4 = 0;
  uVar3 = ~-(uint)(param_2 < param_1) & (uint)((int)param_2 + (3 - (int)param_1)) >> 2;
  if (uVar3 != 0) {
    do {
      pcVar1 = (code *)*param_1;
      if (pcVar1 != (code *)0x0) {
        _guard_check_icall();
        (*pcVar1)();
      }
      param_1 = param_1 + 1;
      uVar4 = uVar4 + 1;
    } while (uVar4 != uVar3);
  }
  FUN_1000ae71(uVar2 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000ddc8(undefined4 *param_1,undefined4 *param_2)

{
  code *pcVar1;
  uint uVar2;
  int iVar3;
  
  uVar2 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  for (; param_1 != param_2; param_1 = param_1 + 1) {
    pcVar1 = (code *)*param_1;
    if (pcVar1 != (code *)0x0) {
      _guard_check_icall();
      iVar3 = (*pcVar1)();
      if (iVar3 != 0) break;
    }
  }
  FUN_1000ae71(uVar2 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000de0d(undefined4 param_1)

{
  FUN_1000e772(&DAT_10023c34,param_1);
  return;
}



void __cdecl FUN_1000de21(undefined4 param_1)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_1000de65();
  if (pcVar2 != (code *)0x0) {
    _guard_check_icall();
    (*pcVar2)(param_1);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_1000de65(void)

{
  byte bVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021da0,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  FUN_10010f4a(0);
  *(undefined4 *)(unaff_EBP + -4) = 0;
  bVar1 = (byte)DAT_10023004 & 0x1f;
  *(uint *)(unaff_EBP + -0x1c) =
       (DAT_10023004 ^ _DAT_10023c34) >> bVar1 | (DAT_10023004 ^ _DAT_10023c34) << 0x20 - bVar1;
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000deae();
  FUN_1000b926();
  return;
}



void FUN_1000deae(void)

{
  FUN_10010f92(0);
  return;
}



void FUN_1000deb7(uint param_1)

{
  FUN_1000ed9d(param_1);
  return;
}



undefined4 __cdecl FUN_1000dec2(int param_1,int param_2)

{
  undefined4 uVar1;
  
  if (param_1 != -0x1f928c9d) {
    return 0;
  }
  uVar1 = FUN_1000dee2(0xe06d7363,param_2);
  return uVar1;
}



void __cdecl FUN_1000dee2(uint param_1,int param_2)

{
  uint *puVar1;
  code *pcVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  int *piVar6;
  uint *puVar7;
  uint *puVar8;
  undefined4 uVar9;
  int iVar10;
  uint uVar11;
  
  uVar5 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  piVar6 = FUN_1001000d();
  if (piVar6 != (int *)0x0) {
    puVar1 = (uint *)*piVar6;
    for (puVar8 = puVar1; puVar8 != puVar1 + 0x24; puVar8 = puVar8 + 3) {
      if (*puVar8 == param_1) goto LAB_1000df25;
    }
    puVar8 = (uint *)0x0;
LAB_1000df25:
    if ((puVar8 != (uint *)0x0) && (pcVar2 = (code *)puVar8[2], pcVar2 != (code *)0x0)) {
      if (pcVar2 == (code *)0x5) {
        puVar8[2] = 0;
      }
      else if (pcVar2 != (code *)0x1) {
        iVar3 = piVar6[1];
        piVar6[1] = param_2;
        if (puVar8[1] == 8) {
          for (puVar7 = puVar1 + 9; puVar7 != puVar1 + 0x24; puVar7 = puVar7 + 3) {
            puVar7[2] = 0;
          }
          iVar4 = piVar6[2];
          if (*puVar8 < 0xc0000092) {
            if (*puVar8 == 0xc0000091) {
              piVar6[2] = 0x84;
            }
            else if (*puVar8 == 0xc000008d) {
              piVar6[2] = 0x82;
            }
            else if (*puVar8 == 0xc000008e) {
              piVar6[2] = 0x83;
            }
            else if (*puVar8 == 0xc000008f) {
              piVar6[2] = 0x86;
            }
            else if (*puVar8 == 0xc0000090) {
              piVar6[2] = 0x81;
            }
          }
          else if (*puVar8 == 0xc0000092) {
            piVar6[2] = 0x8a;
          }
          else if (*puVar8 == 0xc0000093) {
            piVar6[2] = 0x85;
          }
          else if (*puVar8 == 0xc00002b4) {
            piVar6[2] = 0x8e;
          }
          else if (*puVar8 == 0xc00002b5) {
            piVar6[2] = 0x8d;
          }
          iVar10 = piVar6[2];
          uVar9 = 8;
          _guard_check_icall();
          (*pcVar2)(uVar9,iVar10);
          piVar6[2] = iVar4;
        }
        else {
          uVar11 = puVar8[1];
          puVar8[2] = 0;
          _guard_check_icall();
          (*pcVar2)(uVar11);
        }
        piVar6[1] = iVar3;
      }
    }
  }
  FUN_1000ae71(uVar5 ^ (uint)&stack0xfffffffc);
  return;
}



bool __cdecl FUN_1000e055(int param_1)

{
  return param_1 == -0x1f928c9d;
}



void FUN_1000e068(void)

{
  int iVar1;
  int iVar2;
  byte bVar3;
  byte bVar4;
  uint uVar5;
  void *this;
  int unaff_EBP;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  
  FUN_10018910(&DAT_10021dc0,0xc);
  iVar1 = *(int *)(unaff_EBP + 0x10);
  if ((iVar1 == 0) && (uVar5 = FUN_1000e1c2(), (char)uVar5 != '\0')) {
    FUN_1000e206(*(undefined4 *)(unaff_EBP + 8));
  }
  FUN_10010f4a(2);
  *(undefined4 *)(unaff_EBP + -4) = 0;
  if (DAT_10023c40 != '\0') goto LAB_1000e13f;
  LOCK();
  DAT_10023c38 = 1;
  UNLOCK();
  *(undefined4 *)(unaff_EBP + -4) = 1;
  iVar2 = *(int *)(unaff_EBP + 0xc);
  if (iVar2 == 0) {
    bVar4 = (byte)DAT_10023004 & 0x1f;
    bVar3 = 0x20 - bVar4 & 0x1f;
    if (DAT_10023c3c != ((0U >> bVar3 | 0 << 0x20 - bVar3) ^ DAT_10023004)) {
      uVar5 = DAT_10023004 ^ DAT_10023c3c;
      uVar8 = 0;
      uVar7 = 0;
      uVar6 = 0;
      _guard_check_icall();
      (*(code *)(uVar5 >> bVar4 | uVar5 << 0x20 - bVar4))(uVar6,uVar7,uVar8);
    }
LAB_1000e104:
    FUN_1000eb67();
  }
  else if (iVar2 == 1) goto LAB_1000e104;
  *(undefined4 *)(unaff_EBP + -4) = 0;
  if (iVar2 == 0) {
    FUN_1000dd6c((undefined4 *)&DAT_1001b130,(undefined4 *)&DAT_1001b140);
  }
  FUN_1000dd6c((undefined4 *)&DAT_1001b144,(undefined4 *)&DAT_1001b148);
  if (iVar1 == 0) {
    DAT_10023c40 = '\x01';
  }
LAB_1000e13f:
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000e172();
  if (iVar1 != 0) {
    FUN_10018959();
    return;
  }
  FUN_1000e181(this,*(undefined4 *)(unaff_EBP + 8));
  FUN_1000e055(*(int *)**(undefined4 **)(unaff_EBP + -0x14));
  return;
}



void FUN_1000e172(void)

{
  FUN_10010f92(2);
  return;
}



void __thiscall FUN_1000e181(void *this,undefined4 param_1)

{
  code *pcVar1;
  char cVar2;
  undefined4 uVar3;
  int unaff_FS_OFFSET;
  
  cVar2 = FUN_10011387(this);
  if ((cVar2 != '\0') && ((*(uint *)(*(int *)(unaff_FS_OFFSET + 0x30) + 0x68) >> 8 & 1) == 0)) {
    uVar3 = GetCurrentProcess(param_1);
    TerminateProcess(uVar3);
  }
  FUN_1000e206(param_1);
  ExitProcess(param_1);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}



uint FUN_1000e1c2(void)

{
  int *piVar1;
  int *piVar2;
  
  piVar1 = (int *)GetModuleHandleW(0);
  piVar2 = piVar1;
  if ((((piVar1 != (int *)0x0) && (piVar2 = (int *)0x5a4d, (short)*piVar1 == 0x5a4d)) &&
      (piVar2 = (int *)(piVar1[0xf] + (int)piVar1), *piVar2 == 0x4550)) &&
     (((short)piVar2[6] == 0x10b && (0xe < (uint)piVar2[0x1d])))) {
    return CONCAT31((int3)((uint)piVar2 >> 8),piVar2[0x3a] != 0);
  }
  return (uint)piVar2 & 0xffffff00;
}



void __cdecl FUN_1000e206(undefined4 param_1)

{
  int iVar1;
  code *pcVar2;
  int local_c;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  local_c = 0;
  iVar1 = GetModuleHandleExW(0,L"mscoree.dll",&local_c);
  if ((iVar1 != 0) &&
     (pcVar2 = (code *)GetProcAddress(local_c,"CorExitProcess"), pcVar2 != (code *)0x0)) {
    _guard_check_icall();
    (*pcVar2)(param_1);
  }
  if (local_c != 0) {
    FreeLibrary(local_c);
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000e270(undefined4 param_1)

{
  DAT_10023c3c = param_1;
  return;
}



void FUN_1000e28e(void)

{
  FUN_1000e068();
  return;
}



undefined4 FUN_1000e2a4(void)

{
  return DAT_10023c38;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

int __cdecl FUN_1000e2aa(int param_1)

{
  undefined4 *puVar1;
  int *piVar2;
  byte *pbVar3;
  int *piVar4;
  int iVar5;
  uint local_10;
  int *local_c;
  uint local_8;
  
  if ((param_1 == 2) || (param_1 == 1)) {
    FUN_10011dcc();
    iVar5 = 0;
    GetModuleFileNameA(0,&DAT_10023c48,0x104);
    _DAT_100241e8 = &DAT_10023c48;
    if ((DAT_100241e0 == (byte *)0x0) || (pbVar3 = DAT_100241e0, *DAT_100241e0 == 0)) {
      pbVar3 = &DAT_10023c48;
    }
    local_8 = 0;
    local_10 = 0;
    FUN_1000e3ce(pbVar3,(undefined4 *)0x0,(byte *)0x0,(int *)&local_8,(int *)&local_10);
    piVar2 = (int *)FUN_1000e543(local_8,local_10,1);
    piVar4 = piVar2;
    if (piVar2 == (int *)0x0) {
      puVar1 = FUN_1000f661();
      iVar5 = 0xc;
      *puVar1 = 0xc;
    }
    else {
      FUN_1000e3ce(pbVar3,piVar2,(byte *)(piVar2 + local_8),(int *)&local_8,(int *)&local_10);
      if (param_1 == 1) {
        _DAT_100241d4 = local_8 - 1;
        piVar4 = (int *)0x0;
        _DAT_100241d8 = piVar2;
      }
      else {
        local_c = (int *)0x0;
        iVar5 = FUN_100118e7(piVar2,(int *)&local_c);
        piVar2 = local_c;
        if (iVar5 == 0) {
          _DAT_100241d4 = 0;
          iVar5 = *local_c;
          while (iVar5 != 0) {
            local_c = local_c + 1;
            _DAT_100241d4 = _DAT_100241d4 + 1;
            iVar5 = *local_c;
          }
          local_c = (int *)0x0;
          iVar5 = 0;
          _DAT_100241d8 = piVar2;
        }
        FUN_1000ed63((int)local_c);
        local_c = (int *)0x0;
      }
    }
    FUN_1000ed63((int)piVar4);
  }
  else {
    puVar1 = FUN_1000f661();
    iVar5 = 0x16;
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  return iVar5;
}



void __cdecl FUN_1000e3ce(byte *param_1,undefined4 *param_2,byte *param_3,int *param_4,int *param_5)

{
  bool bVar1;
  byte bVar2;
  uint uVar3;
  int iVar4;
  bool bVar5;
  byte *pbVar6;
  byte *pbVar7;
  
  *param_5 = 0;
  *param_4 = 1;
  if (param_2 != (undefined4 *)0x0) {
    *param_2 = param_3;
    param_2 = param_2 + 1;
  }
  bVar5 = false;
  do {
    if (*param_1 == 0x22) {
      bVar5 = !bVar5;
      bVar2 = 0x22;
      pbVar6 = param_1 + 1;
    }
    else {
      *param_5 = *param_5 + 1;
      if (param_3 != (byte *)0x0) {
        *param_3 = *param_1;
        param_3 = param_3 + 1;
      }
      bVar2 = *param_1;
      pbVar6 = param_1 + 1;
      iVar4 = FUN_100120d6(bVar2);
      if (iVar4 != 0) {
        *param_5 = *param_5 + 1;
        if (param_3 != (byte *)0x0) {
          *param_3 = *pbVar6;
          param_3 = param_3 + 1;
        }
        pbVar6 = param_1 + 2;
      }
      if (bVar2 == 0) {
        pbVar6 = pbVar6 + -1;
        goto LAB_1000e45e;
      }
    }
    param_1 = pbVar6;
  } while ((bVar5) || ((bVar2 != 0x20 && (bVar2 != 9))));
  if (param_3 != (byte *)0x0) {
    param_3[-1] = 0;
  }
LAB_1000e45e:
  bVar5 = false;
  while (pbVar7 = pbVar6, *pbVar6 != 0) {
    for (; (*pbVar7 == 0x20 || (*pbVar7 == 9)); pbVar7 = pbVar7 + 1) {
    }
    if (*pbVar7 == 0) break;
    if (param_2 != (undefined4 *)0x0) {
      *param_2 = param_3;
      param_2 = param_2 + 1;
    }
    *param_4 = *param_4 + 1;
    while( true ) {
      bVar1 = true;
      uVar3 = 0;
      for (; *pbVar7 == 0x5c; pbVar7 = pbVar7 + 1) {
        uVar3 = uVar3 + 1;
      }
      pbVar6 = pbVar7;
      if (*pbVar7 == 0x22) {
        if (((uVar3 & 1) == 0) && ((!bVar5 || (pbVar6 = pbVar7 + 1, *pbVar6 != 0x22)))) {
          bVar1 = false;
          bVar5 = !bVar5;
          pbVar6 = pbVar7;
        }
        uVar3 = uVar3 >> 1;
      }
      while (uVar3 != 0) {
        uVar3 = uVar3 - 1;
        if (param_3 != (byte *)0x0) {
          *param_3 = 0x5c;
          param_3 = param_3 + 1;
        }
        *param_5 = *param_5 + 1;
      }
      bVar2 = *pbVar6;
      if ((bVar2 == 0) || ((!bVar5 && ((bVar2 == 0x20 || (bVar2 == 9)))))) break;
      if (bVar1) {
        if (param_3 != (byte *)0x0) {
          *param_3 = bVar2;
          param_3 = param_3 + 1;
        }
        iVar4 = FUN_100120d6(*pbVar6);
        if (iVar4 != 0) {
          pbVar6 = pbVar6 + 1;
          *param_5 = *param_5 + 1;
          if (param_3 != (byte *)0x0) {
            *param_3 = *pbVar6;
            param_3 = param_3 + 1;
          }
        }
        *param_5 = *param_5 + 1;
      }
      pbVar7 = pbVar6 + 1;
    }
    if (param_3 != (byte *)0x0) {
      *param_3 = 0;
      param_3 = param_3 + 1;
    }
    *param_5 = *param_5 + 1;
  }
  if (param_2 != (undefined4 *)0x0) {
    *param_2 = 0;
  }
  *param_4 = *param_4 + 1;
  return;
}



int __cdecl FUN_1000e543(uint param_1,uint param_2,uint param_3)

{
  int iVar1;
  
  if ((param_1 < 0x3fffffff) && (param_2 < (uint)(0xffffffff / (ulonglong)param_3))) {
    if (param_2 * param_3 < param_1 * -4 - 1) {
      iVar1 = FUN_1000ee88(param_2 * param_3 + param_1 * 4,1);
      FUN_1000ed63(0);
      return iVar1;
    }
  }
  return 0;
}



void __cdecl FUN_1000e598(int param_1)

{
  FUN_1000e2aa(param_1);
  return;
}



undefined4 FUN_1000e5a3(void)

{
  char *pcVar1;
  int *piVar2;
  undefined4 uVar3;
  
  if (DAT_10023d50 != 0) {
    return 0;
  }
  FUN_10011dcc();
  pcVar1 = (char *)FUN_1001213e();
  if (pcVar1 == (char *)0x0) {
    uVar3 = 0xffffffff;
  }
  else {
    piVar2 = FUN_1000e5fc(pcVar1);
    if (piVar2 == (int *)0x0) {
      uVar3 = 0xffffffff;
    }
    else {
      DAT_10023d5c = piVar2;
      FUN_1000e772(&DAT_10023d50,piVar2);
      uVar3 = 0;
    }
    FUN_1000ed63(0);
  }
  FUN_1000ed63((int)pcVar1);
  return uVar3;
}



int * __cdecl FUN_1000e5fc(char *param_1)

{
  char cVar1;
  int *piVar2;
  char *pcVar3;
  char *pcVar4;
  int iVar5;
  int *local_8;
  
  iVar5 = 0;
  cVar1 = *param_1;
  pcVar4 = param_1;
  while (cVar1 != '\0') {
    if (cVar1 != '=') {
      iVar5 = iVar5 + 1;
    }
    do {
      cVar1 = *pcVar4;
      pcVar4 = pcVar4 + 1;
    } while (cVar1 != '\0');
    cVar1 = *pcVar4;
  }
  piVar2 = (int *)FUN_1000ee88(iVar5 + 1,4);
  local_8 = piVar2;
  if (piVar2 == (int *)0x0) {
LAB_1000e6ad:
    piVar2 = (int *)0x0;
  }
  else {
    for (; *param_1 != '\0'; param_1 = param_1 + (int)pcVar4) {
      pcVar4 = param_1;
      do {
        cVar1 = *pcVar4;
        pcVar4 = pcVar4 + 1;
      } while (cVar1 != '\0');
      pcVar4 = pcVar4 + (1 - (int)(param_1 + 1));
      if (*param_1 != '=') {
        pcVar3 = (char *)FUN_1000ee88((uint)pcVar4,1);
        if (pcVar3 == (char *)0x0) {
          FUN_1000e6cd(piVar2);
          FUN_1000ed63(0);
          goto LAB_1000e6ad;
        }
        iVar5 = FUN_1000edeb(pcVar3,(int)pcVar4,(int)param_1);
        if (iVar5 != 0) {
                    // WARNING: Subroutine does not return
          FUN_1000f39f();
        }
        *local_8 = (int)pcVar3;
        local_8 = local_8 + 1;
        FUN_1000ed63(0);
      }
    }
  }
  FUN_1000ed63(0);
  return piVar2;
}



void __cdecl FUN_1000e6cd(int *param_1)

{
  int iVar1;
  int *piVar2;
  
  if (param_1 != (int *)0x0) {
    iVar1 = *param_1;
    piVar2 = param_1;
    while (iVar1 != 0) {
      FUN_1000ed63(iVar1);
      piVar2 = piVar2 + 1;
      iVar1 = *piVar2;
    }
    FUN_1000ed63((int)param_1);
  }
  return;
}



void __thiscall FUN_1000e6fc(void *this,undefined *param_1)

{
  void *pvVar1;
  uint uVar2;
  void *pvVar3;
  
  uVar2 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pvVar1 = (void *)((int)this + 4);
  for (; this != pvVar1; this = (void *)((int)this + 4)) {
    pvVar3 = this;
    _guard_check_icall();
    (*(code *)param_1)(pvVar3);
  }
  FUN_1000ae71(uVar2 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000e73c(undefined4 *param_1)

{
  if ((int *)*param_1 != DAT_10023d5c) {
    FUN_1000e6cd((int *)*param_1);
  }
  return;
}



void __cdecl FUN_1000e757(undefined4 *param_1)

{
  if ((int *)*param_1 != DAT_10023d58) {
    FUN_1000e6cd((int *)*param_1);
  }
  return;
}



void __thiscall FUN_1000e772(void *this,undefined4 param_1)

{
  uint uVar1;
  uint uVar2;
  
  uVar2 = 0;
  uVar1 = ~-(uint)((void *)((int)this + 4U) < this) &
          (uint)((int)((int)this + 4U) + (3 - (int)this)) >> 2;
  if (uVar1 != 0) {
    do {
      uVar2 = uVar2 + 1;
      *(undefined4 *)this = param_1;
      this = (void *)((int)this + 4);
    } while (uVar2 != uVar1);
  }
  return;
}



undefined4 thunk_FUN_1000e5a3(void)

{
  char *pcVar1;
  int *piVar2;
  undefined4 uVar3;
  
  if (DAT_10023d50 != 0) {
    return 0;
  }
  FUN_10011dcc();
  pcVar1 = (char *)FUN_1001213e();
  if (pcVar1 == (char *)0x0) {
    uVar3 = 0xffffffff;
  }
  else {
    piVar2 = FUN_1000e5fc(pcVar1);
    if (piVar2 == (int *)0x0) {
      uVar3 = 0xffffffff;
    }
    else {
      DAT_10023d5c = piVar2;
      FUN_1000e772(&DAT_10023d50,piVar2);
      uVar3 = 0;
    }
    FUN_1000ed63(0);
  }
  FUN_1000ed63((int)pcVar1);
  return uVar3;
}



void FUN_1000e7df(void)

{
  undefined4 uVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021de8,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  uVar1 = FUN_1000ea10(*(undefined4 **)(unaff_EBP + 0xc));
  *(undefined4 *)(unaff_EBP + -0x1c) = uVar1;
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000e824();
  FUN_1000b926();
  return;
}



void FUN_1000e824(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000e830(void)

{
  undefined4 uVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021e08,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  uVar1 = FUN_1000e8f0(*(undefined4 **)(unaff_EBP + 0xc));
  *(undefined4 *)(unaff_EBP + -0x1c) = uVar1;
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000e875();
  FUN_1000b926();
  return;
}



void FUN_1000e875(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000e881(void)

{
  FUN_1000e830();
  return;
}



void FUN_1000e8a9(void)

{
  FUN_1000e7df();
  return;
}



uint __cdecl FUN_1000e8d1(uint param_1)

{
  byte bVar1;
  
  bVar1 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
  return (param_1 >> bVar1 | param_1 << 0x20 - bVar1) ^ DAT_10023004;
}



void __fastcall FUN_1000e8f0(undefined4 *param_1)

{
  uint *puVar1;
  byte bVar2;
  uint uVar3;
  uint uVar4;
  uint *puVar5;
  sbyte sVar6;
  uint *puVar7;
  uint *puVar8;
  uint uVar9;
  uint *puVar10;
  uint local_18;
  
  uVar3 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  puVar7 = *(uint **)*param_1;
  if (puVar7 != (uint *)0x0) {
    local_18 = DAT_10023004 & 0x1f;
    sVar6 = (sbyte)local_18;
    puVar10 = (uint *)((*puVar7 ^ DAT_10023004) >> sVar6 | (*puVar7 ^ DAT_10023004) << 0x20 - sVar6)
    ;
    puVar7 = (uint *)((puVar7[1] ^ DAT_10023004) >> sVar6 |
                     (puVar7[1] ^ DAT_10023004) << 0x20 - sVar6);
    if ((puVar10 != (uint *)0x0) && (puVar8 = puVar7, puVar10 != (uint *)0xffffffff)) {
      do {
        sVar6 = (sbyte)local_18;
        bVar2 = 0x20U - sVar6 & 0x1f;
        uVar4 = (0U >> bVar2 | 0 << 0x20 - bVar2) ^ DAT_10023004;
        do {
          puVar7 = puVar7 + -1;
          if (puVar7 < puVar10) {
            if (puVar10 != (uint *)0xffffffff) {
              FUN_1000ed63((int)puVar10);
            }
            bVar2 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
            uVar4 = (0U >> bVar2 | 0 << 0x20 - bVar2) ^ DAT_10023004;
            **(uint **)*param_1 = uVar4;
            *(uint *)(*(int *)*param_1 + 4) = uVar4;
            *(uint *)(*(int *)*param_1 + 8) = uVar4;
            goto LAB_1000ea01;
          }
        } while (*puVar7 == uVar4);
        uVar9 = *puVar7 ^ DAT_10023004;
        *puVar7 = uVar4;
        _guard_check_icall();
        (*(code *)(uVar9 >> sVar6 | uVar9 << 0x20 - sVar6))();
        local_18 = DAT_10023004 & 0x1f;
        uVar9 = **(uint **)*param_1 ^ DAT_10023004;
        uVar4 = (*(uint **)*param_1)[1] ^ DAT_10023004;
        sVar6 = (sbyte)local_18;
        puVar1 = (uint *)(uVar9 >> sVar6 | uVar9 << 0x20 - sVar6);
        puVar5 = (uint *)(uVar4 >> sVar6 | uVar4 << 0x20 - sVar6);
        if ((puVar1 != puVar10) || (puVar5 != puVar8)) {
          puVar7 = puVar5;
          puVar10 = puVar1;
          puVar8 = puVar5;
        }
      } while( true );
    }
  }
LAB_1000ea01:
  FUN_1000ae71(uVar3 ^ (uint)&stack0xfffffffc);
  return;
}



undefined4 __fastcall FUN_1000ea10(undefined4 *param_1)

{
  uint uVar1;
  byte bVar2;
  uint *puVar3;
  uint uVar4;
  uint uVar5;
  uint *puVar6;
  uint uVar7;
  uint *puVar8;
  
  puVar3 = *(uint **)*param_1;
  if (puVar3 == (uint *)0x0) {
    return 0xffffffff;
  }
  bVar2 = (byte)DAT_10023004 & 0x1f;
  puVar8 = (uint *)((puVar3[1] ^ DAT_10023004) >> bVar2 | (puVar3[1] ^ DAT_10023004) << 0x20 - bVar2
                   );
  puVar6 = (uint *)((puVar3[2] ^ DAT_10023004) >> bVar2 | (puVar3[2] ^ DAT_10023004) << 0x20 - bVar2
                   );
  uVar5 = (*puVar3 ^ DAT_10023004) >> bVar2 | (*puVar3 ^ DAT_10023004) << 0x20 - bVar2;
  uVar1 = uVar5;
  if (puVar8 != puVar6) goto LAB_1000eb0a;
  uVar7 = (int)((int)puVar6 - uVar5) >> 2;
  uVar4 = 0x200;
  if (uVar7 < 0x201) {
    uVar4 = uVar7;
  }
  uVar4 = uVar4 + uVar7;
  if (uVar4 == 0) {
    uVar4 = 0x20;
  }
  if (uVar4 < uVar7) {
LAB_1000ea91:
    uVar4 = uVar7 + 4;
    uVar1 = FUN_100121c1(uVar5,uVar4,4);
    FUN_1000ed63(0);
    if (uVar1 == 0) {
      return 0xffffffff;
    }
  }
  else {
    uVar1 = FUN_100121c1(uVar5,uVar4,4);
    FUN_1000ed63(0);
    if (uVar1 == 0) goto LAB_1000ea91;
  }
  puVar8 = (uint *)(uVar1 + uVar7 * 4);
  puVar6 = (uint *)(uVar1 + uVar4 * 4);
  bVar2 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
  uVar5 = (0U >> bVar2 | 0 << 0x20 - bVar2) ^ DAT_10023004;
  uVar4 = ~-(uint)(puVar6 < puVar8) & (uint)((int)puVar6 + (3 - (int)puVar8)) >> 2;
  if (uVar4 != 0) {
    uVar7 = 0;
    puVar3 = puVar8;
    do {
      uVar7 = uVar7 + 1;
      *puVar3 = uVar5;
      puVar3 = puVar3 + 1;
    } while (uVar7 != uVar4);
  }
LAB_1000eb0a:
  uVar5 = FUN_1000e8d1(*(uint *)param_1[1]);
  *puVar8 = uVar5;
  uVar1 = FUN_1000b32f(uVar1);
  **(uint **)*param_1 = uVar1;
  uVar1 = FUN_1000b32f((uint)(puVar8 + 1));
  *(uint *)(*(int *)*param_1 + 4) = uVar1;
  uVar1 = FUN_1000b32f((uint)puVar6);
  *(uint *)(*(int *)*param_1 + 8) = uVar1;
  return 0;
}



void FUN_1000eb51(void)

{
  FUN_1000ebc1();
  return;
}



void FUN_1000eb67(void)

{
  FUN_1000e881();
  return;
}



undefined4 __cdecl FUN_1000eb84(uint *param_1)

{
  byte bVar1;
  undefined4 uVar2;
  uint uVar3;
  
  if (param_1 == (uint *)0x0) {
    uVar2 = 0xffffffff;
  }
  else {
    if (*param_1 == param_1[2]) {
      bVar1 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
      uVar3 = (0U >> bVar1 | 0 << 0x20 - bVar1) ^ DAT_10023004;
      *param_1 = uVar3;
      param_1[1] = uVar3;
      param_1[2] = uVar3;
    }
    uVar2 = 0;
  }
  return uVar2;
}



void FUN_1000ebc1(void)

{
  FUN_1000e8a9();
  return;
}



void FUN_1000ecd9(void)

{
  FUN_10012254(&PTR_LAB_1001bc28,&DAT_1001bca0);
  return;
}



bool FUN_1000eceb(void)

{
  undefined4 *puVar1;
  
  puVar1 = FUN_1001000d();
  return puVar1 != (undefined4 *)0x0;
}



undefined1 FUN_1000ecf6(void)

{
  FUN_1000ff5d();
  return 1;
}



void FUN_1000ecfe(void)

{
  FUN_100122d7(&PTR_LAB_1001bc28,&DAT_1001bca0);
  return;
}



undefined4 FUN_1000ed10(void)

{
  undefined4 uVar1;
  
  uVar1 = FUN_100100be();
  return CONCAT31((int3)((uint)uVar1 >> 8),1);
}



void __cdecl thunk_FUN_1000ed63(int param_1)

{
  int iVar1;
  int *piVar2;
  
  if (param_1 != 0) {
    iVar1 = HeapFree(DAT_100241ec,0,param_1);
    if (iVar1 == 0) {
      piVar2 = FUN_1000f661();
      iVar1 = GetLastError();
      iVar1 = FUN_1000f5e8(iVar1);
      *piVar2 = iVar1;
    }
  }
  return;
}



void __cdecl FUN_1000ed63(int param_1)

{
  int iVar1;
  int *piVar2;
  
  if (param_1 != 0) {
    iVar1 = HeapFree(DAT_100241ec,0,param_1);
    if (iVar1 == 0) {
      piVar2 = FUN_1000f661();
      iVar1 = GetLastError();
      iVar1 = FUN_1000f5e8(iVar1);
      *piVar2 = iVar1;
    }
  }
  return;
}



int __cdecl FUN_1000ed9d(uint param_1)

{
  int iVar1;
  undefined4 *puVar2;
  
  if (param_1 < 0xffffffe1) {
    if (param_1 == 0) {
      param_1 = 1;
    }
    do {
      iVar1 = HeapAlloc(DAT_100241ec,0,param_1);
      if (iVar1 != 0) {
        return iVar1;
      }
      iVar1 = FUN_100126e9();
    } while ((iVar1 != 0) && (iVar1 = FUN_1000de21(param_1), iVar1 != 0));
  }
  puVar2 = FUN_1000f661();
  *puVar2 = 0xc;
  return 0;
}



undefined4 __cdecl FUN_1000edeb(char *param_1,int param_2,int param_3)

{
  char cVar1;
  undefined4 *puVar2;
  char *pcVar3;
  undefined4 uVar4;
  
  if ((param_1 != (char *)0x0) && (param_2 != 0)) {
    if (param_3 != 0) {
      pcVar3 = param_1;
      do {
        cVar1 = pcVar3[param_3 - (int)param_1];
        *pcVar3 = cVar1;
        pcVar3 = pcVar3 + 1;
        if (cVar1 == '\0') break;
        param_2 = param_2 + -1;
      } while (param_2 != 0);
      if (param_2 != 0) {
        return 0;
      }
      *param_1 = '\0';
      puVar2 = FUN_1000f661();
      uVar4 = 0x22;
      goto LAB_1000ee10;
    }
    *param_1 = '\0';
  }
  puVar2 = FUN_1000f661();
  uVar4 = 0x16;
LAB_1000ee10:
  *puVar2 = uVar4;
  FUN_1000f38f();
  return uVar4;
}



void FUN_1000ee45(void)

{
  code *pcVar1;
  int iVar2;
  
  iVar2 = FUN_10012410();
  if (iVar2 != 0) {
    FUN_1001246b();
  }
  if ((DAT_10023080 & 2) != 0) {
    iVar2 = IsProcessorFeaturePresent(0x17);
    if (iVar2 != 0) {
      pcVar1 = (code *)swi(0x29);
      (*pcVar1)();
    }
    FUN_1000f1c5(3,0x40000015,1);
  }
  FUN_1000e28e();
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}



int __cdecl FUN_1000ee88(uint param_1,uint param_2)

{
  int iVar1;
  undefined4 *puVar2;
  int iVar3;
  
  if ((param_1 == 0) || (param_2 <= 0xffffffe0 / param_1)) {
    iVar3 = param_1 * param_2;
    if (iVar3 == 0) {
      iVar3 = 1;
    }
    do {
      iVar1 = HeapAlloc(DAT_100241ec,8,iVar3);
      if (iVar1 != 0) {
        return iVar1;
      }
      iVar1 = FUN_100126e9();
    } while ((iVar1 != 0) && (iVar1 = FUN_1000de21(iVar3), iVar1 != 0));
  }
  puVar2 = FUN_1000f661();
  *puVar2 = 0xc;
  return 0;
}



undefined4 __cdecl FUN_1000eee5(uint param_1,uint param_2)

{
  if (((param_1 & 4) == 0) &&
     (((param_1 & 1) == 0 ||
      (((param_1 = param_1 & 2, param_1 == 0 || (param_2 < 0x80000001)) &&
       ((param_1 != 0 || (param_2 < 0x80000000)))))))) {
    return param_1 & 0xffffff00;
  }
  return CONCAT31((int3)(param_1 >> 8),1);
}



uint __cdecl FUN_1000ef18(int *param_1,byte *param_2,undefined4 *param_3,uint param_4,char param_5)

{
  byte bVar1;
  undefined4 uVar2;
  undefined4 *puVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  byte bVar7;
  uint uVar8;
  int local_2c;
  int local_28 [2];
  char local_20;
  byte *local_1c;
  uint local_18;
  uint local_14;
  uint local_10;
  uint local_c;
  byte local_8;
  undefined3 uStack_7;
  
  uVar2 = FUN_1000dbb1((int *)&param_2);
  uVar8 = param_4;
  if ((char)uVar2 != '\0') {
    if ((param_4 == 0) || ((1 < (int)param_4 && ((int)param_4 < 0x25)))) {
      FUN_1000ceb0(&local_2c,param_1);
      local_10 = 0;
      local_1c = param_2;
      do {
        bVar7 = *param_2;
        param_2 = param_2 + 1;
        _local_8 = CONCAT31(uStack_7,bVar7);
        iVar4 = FUN_1000f192((uint)bVar7,8,local_28);
      } while (iVar4 != 0);
      local_c = (uint)(param_5 != '\0');
      if (bVar7 == 0x2d) {
        local_c = local_c | 2;
LAB_1000efbb:
        bVar7 = *param_2;
        param_2 = param_2 + 1;
        _local_8 = CONCAT31(uStack_7,bVar7);
      }
      else if (bVar7 == 0x2b) goto LAB_1000efbb;
      if ((uVar8 == 0) || (uVar8 == 0x10)) {
        if ((byte)(bVar7 - 0x30) < 10) {
          iVar4 = (char)bVar7 + -0x30;
        }
        else if ((byte)(bVar7 + 0x9f) < 0x1a) {
          iVar4 = (char)bVar7 + -0x57;
        }
        else if ((byte)(bVar7 + 0xbf) < 0x1a) {
          iVar4 = (char)bVar7 + -0x37;
        }
        else {
          iVar4 = -1;
        }
        if (iVar4 == 0) {
          bVar1 = *param_2;
          local_14 = CONCAT31(local_14._1_3_,bVar1);
          if ((bVar1 == 0x78) || (bVar1 == 0x58)) {
            if (uVar8 == 0) {
              uVar8 = 0x10;
            }
            bVar7 = param_2[1];
            param_2 = param_2 + 2;
            _local_8 = CONCAT31(uStack_7,bVar7);
          }
          else {
            if (uVar8 == 0) {
              uVar8 = 8;
            }
            param_2 = param_2 + 1;
            FUN_1000f140(&param_2,bVar1);
          }
        }
        else if (uVar8 == 0) {
          uVar8 = 10;
        }
      }
      local_14 = (uint)(0xffffffff / (ulonglong)uVar8);
      local_18 = (uint)(0xffffffff % (ulonglong)uVar8);
      while( true ) {
        if ((byte)(bVar7 - 0x30) < 10) {
          uVar5 = (int)(char)bVar7 - 0x30;
        }
        else if ((byte)(bVar7 + 0x9f) < 0x1a) {
          uVar5 = (int)(char)bVar7 - 0x57;
        }
        else if ((byte)(bVar7 + 0xbf) < 0x1a) {
          uVar5 = (int)(char)bVar7 - 0x37;
        }
        else {
          uVar5 = 0xffffffff;
        }
        if ((uVar5 == 0xffffffff) || (uVar8 <= uVar5)) break;
        uVar6 = local_c | 8;
        if ((local_10 < local_14) || ((local_10 == local_14 && (uVar5 <= local_18)))) {
          local_10 = local_10 * uVar8 + uVar5;
        }
        else {
          uVar6 = local_c | 0xc;
        }
        bVar7 = *param_2;
        param_2 = param_2 + 1;
        _local_8 = CONCAT31(uStack_7,bVar7);
        local_c = uVar6;
      }
      FUN_1000f140(&param_2,(char)_local_8);
      uVar5 = local_c;
      uVar8 = local_10;
      if ((local_c & 8) == 0) {
        uVar8 = 0;
        param_2 = local_1c;
      }
      else {
        uVar2 = FUN_1000eee5(local_c,local_10);
        if ((char)uVar2 == '\0') {
          if ((uVar5 & 2) != 0) {
            uVar8 = -uVar8;
          }
        }
        else {
          puVar3 = FUN_1000f661();
          *puVar3 = 0x22;
          if ((uVar5 & 1) == 0) {
            uVar8 = 0xffffffff;
          }
          else if ((uVar5 & 2) == 0) {
            uVar8 = 0x7fffffff;
          }
          else {
            uVar8 = 0x80000000;
          }
        }
      }
      if (local_20 != '\0') {
        *(uint *)(local_2c + 0x350) = *(uint *)(local_2c + 0x350) & 0xfffffffd;
      }
      goto LAB_1000ef51;
    }
    puVar3 = FUN_1000f661();
    *puVar3 = 0x16;
    FUN_1000f38f();
  }
  uVar8 = 0;
LAB_1000ef51:
  if (param_3 != (undefined4 *)0x0) {
    *param_3 = param_2;
  }
  return uVar8;
}



void __thiscall FUN_1000f140(void *this,char param_1)

{
  undefined4 *puVar1;
  
  *(int *)this = *(int *)this + -1;
  if ((param_1 != '\0') && (**(char **)this != param_1)) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  return;
}



ushort __cdecl FUN_1000f168(int param_1,ushort param_2,undefined4 *param_3)

{
  ushort uVar1;
  int iVar2;
  
  if (param_3 == (undefined4 *)0x0) {
    iVar2 = FUN_100126ef();
    uVar1 = *(ushort *)(iVar2 + param_1 * 2);
  }
  else {
    uVar1 = *(ushort *)(*(int *)*param_3 + param_1 * 2);
  }
  return uVar1 & param_2;
}



void __cdecl FUN_1000f192(int param_1,undefined4 param_2,int *param_3)

{
  if ((param_3 == (int *)0x0) || (*(int *)(*param_3 + 4) < 2)) {
    FUN_1000f168(param_1,(ushort)param_2,param_3);
  }
  else {
    FUN_10012715(param_1,param_2,param_3);
  }
  return;
}



void __cdecl FUN_1000f1c5(int param_1,int param_2,undefined4 param_3)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  int local_324;
  undefined4 local_320;
  int local_2d4 [39];
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  if (param_1 != -1) {
    FUN_1000b877();
  }
  FUN_1000c000(&local_324,0,(undefined1 *)0x50);
  FUN_1000c000(local_2d4,0,(undefined1 *)0x2cc);
  local_2d4[0] = 0x10001;
  local_324 = param_2;
  local_320 = param_3;
  iVar2 = IsDebuggerPresent();
  SetUnhandledExceptionFilter();
  iVar3 = UnhandledExceptionFilter();
  if (((iVar3 == 0) && (iVar2 == 0)) && (param_1 != -1)) {
    FUN_1000b877();
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_1000f300(undefined4 param_1)

{
  FUN_1000e772(&DAT_10023d78,param_1);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void __cdecl
FUN_1000f314(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
            undefined4 param_5)

{
  uint uVar1;
  undefined4 *puVar2;
  byte bVar3;
  code *pcVar4;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  puVar2 = FUN_1001000d();
  if (((puVar2 == (undefined4 *)0x0) || (pcVar4 = (code *)puVar2[0xd7], pcVar4 == (code *)0x0)) &&
     (bVar3 = (byte)DAT_10023004 & 0x1f,
     pcVar4 = (code *)((DAT_10023004 ^ _DAT_10023d78) >> bVar3 |
                      (DAT_10023004 ^ _DAT_10023d78) << 0x20 - bVar3), pcVar4 == (code *)0x0)) {
                    // WARNING: Subroutine does not return
    FUN_1000f39f();
  }
  _guard_check_icall();
  (*pcVar4)(param_1,param_2,param_3,param_4,param_5);
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_1000f38f(void)

{
  FUN_1000f314(0,0,0,0,0);
  return;
}



void FUN_1000f39f(void)

{
  code *pcVar1;
  int iVar2;
  undefined4 uVar3;
  
  iVar2 = IsProcessorFeaturePresent(0x17);
  if (iVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)();
  }
  FUN_1000f1c5(2,-0x3ffffbe9,1);
  uVar3 = GetCurrentProcess(0xc0000417);
  TerminateProcess(uVar3);
  return;
}



void __cdecl FUN_1000f3d2(int param_1,int *param_2)

{
  int local_14;
  int local_10 [2];
  char local_8;
  
  FUN_1000ceb0(&local_14,param_2);
  FUN_1000f192(param_1,4,local_10);
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return;
}



uint __cdecl FUN_1000f40a(int param_1)

{
  uint uVar1;
  
  if (DAT_10023d90 != 0) {
    uVar1 = FUN_1000f3d2(param_1,(int *)0x0);
    return uVar1;
  }
  return *(ushort *)(PTR_DAT_10023138 + param_1 * 2) & 4;
}



uint __cdecl FUN_1000f437(uint param_1,uint param_2,int *param_3)

{
  bool bVar1;
  ushort uVar2;
  undefined2 extraout_var;
  undefined4 *puVar3;
  int iVar4;
  uint uVar5;
  int local_20;
  int local_1c [2];
  char local_14;
  int local_10;
  undefined2 local_c;
  undefined1 local_a;
  undefined2 local_8;
  undefined1 local_6;
  
  FUN_1000ceb0(&local_20,param_3);
  if (param_1 < 0x100) {
    bVar1 = FUN_1000f581(param_1,local_1c);
    if (bVar1) {
      uVar5 = (uint)*(byte *)(*(int *)(local_1c[0] + 0x94) + param_1);
      if (local_14 == '\0') {
        return uVar5;
      }
      *(uint *)(local_20 + 0x350) = *(uint *)(local_20 + 0x350) & 0xfffffffd;
      return uVar5;
    }
    if (local_14 == '\0') {
      return param_1;
    }
    *(uint *)(local_20 + 0x350) = *(uint *)(local_20 + 0x350) & 0xfffffffd;
    return param_1;
  }
  local_8 = 0;
  local_6 = 0;
  if (1 < *(int *)(local_1c[0] + 4)) {
    local_10 = (int)param_1 >> 8;
    uVar2 = FUN_100127e7((byte)(param_1 >> 8),local_1c);
    if (CONCAT22(extraout_var,uVar2) != 0) {
      local_8 = CONCAT11((byte)param_1,(char)local_10);
      local_6 = 0;
      iVar4 = 2;
      goto LAB_1000f4f7;
    }
  }
  puVar3 = FUN_1000f661();
  *puVar3 = 0x2a;
  iVar4 = 1;
  local_8 = (ushort)(byte)param_1;
LAB_1000f4f7:
  local_c = 0;
  local_a = 0;
  iVar4 = FUN_10012a3d(local_1c,*(int *)(local_1c[0] + 0xa8),param_2,(char *)&local_8,iVar4,&local_c
                       ,3,*(int *)(local_1c[0] + 8),1);
  if (iVar4 == 0) {
    if (local_14 != '\0') {
      *(uint *)(local_20 + 0x350) = *(uint *)(local_20 + 0x350) & 0xfffffffd;
    }
  }
  else if (iVar4 == 1) {
    param_1 = (uint)(byte)local_c;
    if (local_14 != '\0') {
      *(uint *)(local_20 + 0x350) = *(uint *)(local_20 + 0x350) & 0xfffffffd;
    }
  }
  else {
    param_1 = (uint)CONCAT11((byte)local_c,local_c._1_1_);
    if (local_14 != '\0') {
      *(uint *)(local_20 + 0x350) = *(uint *)(local_20 + 0x350) & 0xfffffffd;
    }
  }
  return param_1;
}



bool __cdecl FUN_1000f581(int param_1,int *param_2)

{
  int iVar1;
  
  iVar1 = FUN_1000f192(param_1,1,param_2);
  return iVar1 != 0;
}



void __cdecl FUN_1000f59e(uint param_1,int *param_2)

{
  FUN_1000f437(param_1,0x100,param_2);
  return;
}



uint __cdecl FUN_1000f5b8(uint param_1)

{
  if (DAT_10023d90 == 0) {
    if (param_1 - 0x41 < 0x1a) {
      param_1 = param_1 + 0x20;
    }
  }
  else {
    param_1 = FUN_1000f59e(param_1,(int *)0x0);
  }
  return param_1;
}



int __cdecl FUN_1000f5e8(int param_1)

{
  uint uVar1;
  
  uVar1 = 0;
  do {
    if (param_1 == (&DAT_1001bca0)[uVar1 * 2]) {
      return *(int *)(&UNK_1001bca4 + uVar1 * 8);
    }
    uVar1 = uVar1 + 1;
  } while (uVar1 < 0x2d);
  if (param_1 - 0x13U < 0x12) {
    return 0xd;
  }
  return (-(uint)(0xe < param_1 - 0xbcU) & 0xe) + 8;
}



void __cdecl FUN_1000f62b(int param_1)

{
  int *piVar1;
  int iVar2;
  
  piVar1 = FUN_1000f64e();
  *piVar1 = param_1;
  iVar2 = FUN_1000f5e8(param_1);
  piVar1 = FUN_1000f661();
  *piVar1 = iVar2;
  return;
}



undefined4 * FUN_1000f64e(void)

{
  undefined4 *puVar1;
  
  puVar1 = FUN_1001000d();
  if (puVar1 == (undefined4 *)0x0) {
    return (undefined4 *)&DAT_10023088;
  }
  return puVar1 + 5;
}



undefined4 * FUN_1000f661(void)

{
  undefined4 *puVar1;
  
  puVar1 = FUN_1001000d();
  if (puVar1 == (undefined4 *)0x0) {
    return (undefined4 *)&DAT_10023084;
  }
  return puVar1 + 4;
}



void __cdecl FUN_1000f674(undefined4 *param_1,undefined4 param_2,undefined4 *param_3)

{
  *param_1 = param_2;
  param_1[1] = param_3;
  if (param_3 != (undefined4 *)0x0) {
    *param_3 = param_2;
  }
  return;
}



void __cdecl FUN_1000f68f(undefined4 param_1,undefined4 *param_2,uint param_3)

{
  byte *extraout_var;
  undefined4 *extraout_var_00;
  char cVar1;
  
  cVar1 = '\x01';
  FUN_1000f674((undefined4 *)&stack0xffffffe8,param_1,param_2);
  FUN_1000ef18((int *)0x0,extraout_var,extraout_var_00,param_3,cVar1);
  return;
}



undefined4 __cdecl FUN_1000f6bb(ushort *param_1,byte *param_2,uint param_3,int *param_4)

{
  uint uVar1;
  ushort uVar2;
  undefined2 extraout_var;
  int iVar3;
  undefined4 *puVar4;
  undefined4 uVar5;
  int local_14;
  int local_10 [2];
  char local_8;
  
  if ((param_2 == (byte *)0x0) || (param_3 == 0)) {
    return 0;
  }
  if (*param_2 == 0) {
    if (param_1 == (ushort *)0x0) {
      return 0;
    }
    *param_1 = 0;
    return 0;
  }
  FUN_1000ceb0(&local_14,param_4);
  if (*(int *)(local_10[0] + 0xa8) == 0) {
    if (param_1 != (ushort *)0x0) {
      *param_1 = (ushort)*param_2;
    }
    uVar5 = 1;
    goto LAB_1000f79d;
  }
  uVar2 = FUN_100127e7(*param_2,local_10);
  if (CONCAT22(extraout_var,uVar2) == 0) {
    uVar5 = 1;
    iVar3 = MultiByteToWideChar(*(undefined4 *)(local_10[0] + 8),9,param_2,1,param_1,
                                param_1 != (ushort *)0x0);
    if (iVar3 != 0) goto LAB_1000f79d;
LAB_1000f78f:
    puVar4 = FUN_1000f661();
    uVar5 = 0xffffffff;
    *puVar4 = 0x2a;
  }
  else {
    if (*(int *)(local_10[0] + 4) < 2) {
LAB_1000f75c:
      uVar1 = *(uint *)(local_10[0] + 4);
LAB_1000f75f:
      if ((param_3 < uVar1) || (param_2[1] == 0)) goto LAB_1000f78f;
    }
    else {
      uVar1 = *(uint *)(local_10[0] + 4);
      if ((int)param_3 < (int)uVar1) goto LAB_1000f75f;
      iVar3 = MultiByteToWideChar(*(undefined4 *)(local_10[0] + 8),9,param_2,
                                  *(undefined4 *)(local_10[0] + 4),param_1,param_1 != (ushort *)0x0)
      ;
      if (iVar3 == 0) goto LAB_1000f75c;
    }
    uVar5 = *(undefined4 *)(local_10[0] + 4);
  }
LAB_1000f79d:
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
    return uVar5;
  }
  return uVar5;
}



void __cdecl FUN_1000f7b5(ushort *param_1,byte *param_2,uint param_3)

{
  FUN_1000f6bb(param_1,param_2,param_3,(int *)0x0);
  return;
}



undefined4 __cdecl
FUN_1000f7cf(int *param_1,int *param_2,undefined1 *param_3,ushort param_4,int *param_5)

{
  undefined4 *puVar1;
  int iVar2;
  undefined4 unaff_ESI;
  int local_18;
  int local_14;
  char local_c;
  int local_8;
  
  if ((param_2 == (int *)0x0) && (param_3 != (undefined1 *)0x0)) {
    if (param_1 == (int *)0x0) {
      return unaff_ESI;
    }
    *param_1 = 0;
    return unaff_ESI;
  }
  if (param_1 != (int *)0x0) {
    *param_1 = -1;
  }
  if ((undefined1 *)0x7fffffff < param_3) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
    return unaff_ESI;
  }
  FUN_1000ceb0(&local_18,param_5);
  if (*(int *)(local_14 + 0xa8) == 0) {
    if (param_4 < 0x100) {
      if (param_2 != (int *)0x0) {
        if (param_3 == (undefined1 *)0x0) goto LAB_1000f8dc;
        *(char *)param_2 = (char)param_4;
      }
      if (param_1 != (int *)0x0) {
        *param_1 = 1;
      }
      goto LAB_1000f85c;
    }
    if ((param_2 != (int *)0x0) && (param_3 != (undefined1 *)0x0)) {
      FUN_1000c000(param_2,0,param_3);
    }
  }
  else {
    local_8 = 0;
    iVar2 = WideCharToMultiByte(*(undefined4 *)(local_14 + 8),0,&param_4,1,param_2,param_3,0,
                                &local_8);
    if (iVar2 == 0) {
      iVar2 = GetLastError();
      if (iVar2 == 0x7a) {
        if ((param_2 != (int *)0x0) && (param_3 != (undefined1 *)0x0)) {
          FUN_1000c000(param_2,0,param_3);
        }
LAB_1000f8dc:
        puVar1 = FUN_1000f661();
        *puVar1 = 0x22;
        FUN_1000f38f();
        goto LAB_1000f85c;
      }
    }
    else if (local_8 == 0) {
      if (param_1 != (int *)0x0) {
        *param_1 = iVar2;
      }
      goto LAB_1000f85c;
    }
  }
  puVar1 = FUN_1000f661();
  *puVar1 = 0x2a;
LAB_1000f85c:
  if (local_c != '\0') {
    *(uint *)(local_18 + 0x350) = *(uint *)(local_18 + 0x350) & 0xfffffffd;
  }
  return unaff_ESI;
}



void __cdecl FUN_1000f8f0(int *param_1,int *param_2,undefined1 *param_3,ushort param_4)

{
  FUN_1000f7cf(param_1,param_2,param_3,param_4,(int *)0x0);
  return;
}



uint __cdecl FUN_1000f90d(char *param_1,uint param_2)

{
  undefined1 auVar1 [32];
  char *pcVar2;
  uint uVar3;
  undefined1 (*pauVar4) [32];
  uint uVar5;
  undefined1 (*pauVar6) [32];
  char *pcVar7;
  undefined1 auVar8 [16];
  undefined1 in_ZMM1 [64];
  undefined1 auVar9 [64];
  
  if (DAT_10023b74 < 5) {
    if (DAT_10023b74 < 1) {
      for (pcVar2 = param_1; (pcVar2 != param_1 + param_2 && (*pcVar2 != '\0')); pcVar2 = pcVar2 + 1
          ) {
      }
      uVar3 = (int)pcVar2 - (int)param_1;
    }
    else {
      uVar5 = -(uint)(((uint)param_1 & 0xf) != 0) & 0x10 - ((uint)param_1 & 0xf);
      if (param_2 < uVar5) {
        uVar5 = param_2;
      }
      for (pcVar2 = param_1; (pcVar2 != param_1 + uVar5 && (*pcVar2 != '\0')); pcVar2 = pcVar2 + 1)
      {
      }
      uVar3 = (int)pcVar2 - (int)param_1;
      if (uVar3 == uVar5) {
        pcVar2 = param_1 + uVar3;
        auVar9 = ZEXT4864(in_ZMM1._16_48_) << 0x80;
        pcVar7 = pcVar2 + ((param_2 - uVar5) - (param_2 - uVar5 & 0xf));
        while ((pcVar2 != pcVar7 &&
               (auVar8[0] = -(*pcVar2 == '\0'), auVar8[1] = -(pcVar2[1] == '\0'),
               auVar8[2] = -(pcVar2[2] == '\0'), auVar8[3] = -(pcVar2[3] == '\0'),
               auVar8[4] = -(pcVar2[4] == '\0'), auVar8[5] = -(pcVar2[5] == '\0'),
               auVar8[6] = -(pcVar2[6] == '\0'), auVar8[7] = -(pcVar2[7] == '\0'),
               auVar8[8] = -(pcVar2[8] == auVar9[8]), auVar8[9] = -(pcVar2[9] == auVar9[9]),
               auVar8[10] = -(pcVar2[10] == auVar9[10]), auVar8[0xb] = -(pcVar2[0xb] == auVar9[0xb])
               , auVar8[0xc] = -(pcVar2[0xc] == auVar9[0xc]),
               auVar8[0xd] = -(pcVar2[0xd] == auVar9[0xd]),
               auVar8[0xe] = -(pcVar2[0xe] == auVar9[0xe]),
               auVar8[0xf] = -(pcVar2[0xf] == auVar9[0xf]),
               (((((((((((((((SUB161(auVar8 >> 7,0) & 1) == 0 && (SUB161(auVar8 >> 0xf,0) & 1) == 0)
                           && (SUB161(auVar8 >> 0x17,0) & 1) == 0) &&
                          (SUB161(auVar8 >> 0x1f,0) & 1) == 0) &&
                         (SUB161(auVar8 >> 0x27,0) & 1) == 0) && (SUB161(auVar8 >> 0x2f,0) & 1) == 0
                        ) && (SUB161(auVar8 >> 0x37,0) & 1) == 0) &&
                      (SUB161(auVar8 >> 0x3f,0) & 1) == 0) && (SUB161(auVar8 >> 0x47,0) & 1) == 0)
                    && (SUB161(auVar8 >> 0x4f,0) & 1) == 0) && (SUB161(auVar8 >> 0x57,0) & 1) == 0)
                  && (SUB161(auVar8 >> 0x5f,0) & 1) == 0) && (SUB161(auVar8 >> 0x67,0) & 1) == 0) &&
                (SUB161(auVar8 >> 0x6f,0) & 1) == 0) && (SUB161(auVar8 >> 0x77,0) & 1) == 0) &&
               -1 < auVar8[0xf]))) {
          pcVar2 = pcVar2 + 0x10;
        }
        for (; (pcVar2 != param_1 + param_2 && (*pcVar2 != '\0')); pcVar2 = pcVar2 + 1) {
        }
        uVar3 = (int)pcVar2 - (int)param_1;
      }
    }
  }
  else {
    uVar5 = -(uint)(((uint)param_1 & 0x1f) != 0) & 0x20 - ((uint)param_1 & 0x1f);
    if (param_2 < uVar5) {
      uVar5 = param_2;
    }
    for (pcVar2 = param_1; (pcVar2 != param_1 + uVar5 && (*pcVar2 != '\0')); pcVar2 = pcVar2 + 1) {
    }
    uVar3 = (int)pcVar2 - (int)param_1;
    if (uVar3 == uVar5) {
      pauVar4 = (undefined1 (*) [32])(param_1 + uVar3);
      pauVar6 = (undefined1 (*) [32])(((param_2 - uVar5) - (param_2 - uVar5 & 0x1f)) + (int)pauVar4)
      ;
      while ((pauVar4 != pauVar6 &&
             (auVar1 = vpcmpeqb_avx2(ZEXT1232(ZEXT812(0)),*pauVar4),
             (((((((((((((((((((((((((((((((SUB321(auVar1 >> 7,0) & 1) == 0 &&
                                          (SUB321(auVar1 >> 0xf,0) & 1) == 0) &&
                                         (SUB321(auVar1 >> 0x17,0) & 1) == 0) &&
                                        (SUB321(auVar1 >> 0x1f,0) & 1) == 0) &&
                                       (SUB321(auVar1 >> 0x27,0) & 1) == 0) &&
                                      (SUB321(auVar1 >> 0x2f,0) & 1) == 0) &&
                                     (SUB321(auVar1 >> 0x37,0) & 1) == 0) &&
                                    (SUB321(auVar1 >> 0x3f,0) & 1) == 0) &&
                                   (SUB321(auVar1 >> 0x47,0) & 1) == 0) &&
                                  (SUB321(auVar1 >> 0x4f,0) & 1) == 0) &&
                                 (SUB321(auVar1 >> 0x57,0) & 1) == 0) &&
                                (SUB321(auVar1 >> 0x5f,0) & 1) == 0) &&
                               (SUB321(auVar1 >> 0x67,0) & 1) == 0) &&
                              (SUB321(auVar1 >> 0x6f,0) & 1) == 0) &&
                             (SUB321(auVar1 >> 0x77,0) & 1) == 0) &&
                            SUB321(auVar1 >> 0x7f,0) == '\0') && (SUB321(auVar1 >> 0x87,0) & 1) == 0
                           ) && (SUB321(auVar1 >> 0x8f,0) & 1) == 0) &&
                         (SUB321(auVar1 >> 0x97,0) & 1) == 0) && (SUB321(auVar1 >> 0x9f,0) & 1) == 0
                        ) && (SUB321(auVar1 >> 0xa7,0) & 1) == 0) &&
                      (SUB321(auVar1 >> 0xaf,0) & 1) == 0) && (SUB321(auVar1 >> 0xb7,0) & 1) == 0)
                    && SUB321(auVar1 >> 0xbf,0) == '\0') && (SUB321(auVar1 >> 199,0) & 1) == 0) &&
                  (SUB321(auVar1 >> 0xcf,0) & 1) == 0) && (SUB321(auVar1 >> 0xd7,0) & 1) == 0) &&
                (SUB321(auVar1 >> 0xdf,0) & 1) == 0) && (SUB321(auVar1 >> 0xe7,0) & 1) == 0) &&
              (SUB321(auVar1 >> 0xef,0) & 1) == 0) && (SUB321(auVar1 >> 0xf7,0) & 1) == 0) &&
             -1 < auVar1[0x1f]))) {
        pauVar4 = pauVar4 + 1;
      }
      for (; (pauVar4 != (undefined1 (*) [32])(param_1 + param_2) && ((*pauVar4)[0] != '\0'));
          pauVar4 = (undefined1 (*) [32])(*pauVar4 + 1)) {
      }
      uVar3 = (int)pauVar4 - (int)param_1;
    }
  }
  return uVar3;
}



uint __cdecl FUN_1000fa34(short *param_1,uint param_2)

{
  undefined1 (*pauVar1) [32];
  short *psVar2;
  undefined1 auVar3 [32];
  uint uVar4;
  undefined1 (*pauVar5) [32];
  short *psVar6;
  int iVar7;
  uint uVar8;
  undefined1 auVar9 [16];
  undefined1 in_ZMM1 [64];
  undefined1 auVar10 [64];
  
  psVar6 = param_1;
  if (DAT_10023b74 < 5) {
    if (DAT_10023b74 < 1) {
      for (; (psVar6 != param_1 + param_2 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
      }
    }
    else {
      if (((uint)param_1 & 1) == 0) {
        uVar8 = (-(uint)(((uint)param_1 & 0xf) != 0) & 0x10 - ((uint)param_1 & 0xf)) >> 1;
        if (param_2 < uVar8) {
          uVar8 = param_2;
        }
        for (; (psVar6 != param_1 + uVar8 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
        }
        uVar4 = (int)psVar6 - (int)param_1 >> 1;
        if (uVar4 != uVar8) {
          return uVar4;
        }
        psVar6 = param_1 + uVar4;
        auVar10 = ZEXT4864(in_ZMM1._16_48_) << 0x80;
        psVar2 = psVar6 + ((param_2 - uVar8) - (param_2 - uVar8 & 0xf));
        for (; psVar6 != psVar2; psVar6 = psVar6 + 8) {
          auVar9._0_2_ = -(ushort)(*psVar6 == 0);
          auVar9._2_2_ = -(ushort)(psVar6[1] == 0);
          auVar9._4_2_ = -(ushort)(psVar6[2] == 0);
          auVar9._6_2_ = -(ushort)(psVar6[3] == 0);
          auVar9._8_2_ = -(ushort)(psVar6[4] == auVar10._8_2_);
          auVar9._10_2_ = -(ushort)(psVar6[5] == auVar10._10_2_);
          auVar9._12_2_ = -(ushort)(psVar6[6] == auVar10._12_2_);
          auVar9._14_2_ = -(ushort)(psVar6[7] == auVar10._14_2_);
          if ((((((((((((((((SUB161(auVar9 >> 7,0) & 1) != 0 || (SUB161(auVar9 >> 0xf,0) & 1) != 0)
                          || (SUB161(auVar9 >> 0x17,0) & 1) != 0) ||
                         (SUB161(auVar9 >> 0x1f,0) & 1) != 0) || (SUB161(auVar9 >> 0x27,0) & 1) != 0
                        ) || (SUB161(auVar9 >> 0x2f,0) & 1) != 0) ||
                      (SUB161(auVar9 >> 0x37,0) & 1) != 0) || (SUB161(auVar9 >> 0x3f,0) & 1) != 0)
                    || (SUB161(auVar9 >> 0x47,0) & 1) != 0) || (SUB161(auVar9 >> 0x4f,0) & 1) != 0)
                  || (SUB161(auVar9 >> 0x57,0) & 1) != 0) || (SUB161(auVar9 >> 0x5f,0) & 1) != 0) ||
                (SUB161(auVar9 >> 0x67,0) & 1) != 0) || (SUB161(auVar9 >> 0x6f,0) & 1) != 0) ||
              (auVar9._14_2_ >> 7 & 1) != 0) || (auVar9._14_2_ & 0x8000) != 0) break;
        }
        for (; (psVar6 != param_1 + param_2 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
        }
        iVar7 = (int)psVar6 - (int)param_1;
        goto LAB_1000fbe1;
      }
      for (; (psVar6 != param_1 + param_2 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
      }
    }
  }
  else {
    if (((uint)param_1 & 1) == 0) {
      uVar8 = (-(uint)(((uint)param_1 & 0x1f) != 0) & 0x20 - ((uint)param_1 & 0x1f)) >> 1;
      if (param_2 < uVar8) {
        uVar8 = param_2;
      }
      for (; (psVar6 != param_1 + uVar8 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
      }
      uVar4 = (int)psVar6 - (int)param_1 >> 1;
      if (uVar4 != uVar8) {
        return uVar4;
      }
      pauVar5 = (undefined1 (*) [32])(param_1 + uVar4);
      pauVar1 = (undefined1 (*) [32])
                ((int)pauVar5 + ((param_2 - uVar8) - (param_2 - uVar8 & 0x1f)) * 2);
      while ((pauVar5 != pauVar1 &&
             (auVar3 = vpcmpeqw_avx2(ZEXT1232(ZEXT812(0)),*pauVar5),
             (((((((((((((((((((((((((((((((SUB321(auVar3 >> 7,0) & 1) == 0 &&
                                          (SUB321(auVar3 >> 0xf,0) & 1) == 0) &&
                                         (SUB321(auVar3 >> 0x17,0) & 1) == 0) &&
                                        (SUB321(auVar3 >> 0x1f,0) & 1) == 0) &&
                                       (SUB321(auVar3 >> 0x27,0) & 1) == 0) &&
                                      (SUB321(auVar3 >> 0x2f,0) & 1) == 0) &&
                                     (SUB321(auVar3 >> 0x37,0) & 1) == 0) &&
                                    (SUB321(auVar3 >> 0x3f,0) & 1) == 0) &&
                                   (SUB321(auVar3 >> 0x47,0) & 1) == 0) &&
                                  (SUB321(auVar3 >> 0x4f,0) & 1) == 0) &&
                                 (SUB321(auVar3 >> 0x57,0) & 1) == 0) &&
                                (SUB321(auVar3 >> 0x5f,0) & 1) == 0) &&
                               (SUB321(auVar3 >> 0x67,0) & 1) == 0) &&
                              (SUB321(auVar3 >> 0x6f,0) & 1) == 0) &&
                             (SUB321(auVar3 >> 0x77,0) & 1) == 0) &&
                            SUB321(auVar3 >> 0x7f,0) == '\0') && (SUB321(auVar3 >> 0x87,0) & 1) == 0
                           ) && (SUB321(auVar3 >> 0x8f,0) & 1) == 0) &&
                         (SUB321(auVar3 >> 0x97,0) & 1) == 0) && (SUB321(auVar3 >> 0x9f,0) & 1) == 0
                        ) && (SUB321(auVar3 >> 0xa7,0) & 1) == 0) &&
                      (SUB321(auVar3 >> 0xaf,0) & 1) == 0) && (SUB321(auVar3 >> 0xb7,0) & 1) == 0)
                    && SUB321(auVar3 >> 0xbf,0) == '\0') && (SUB321(auVar3 >> 199,0) & 1) == 0) &&
                  (SUB321(auVar3 >> 0xcf,0) & 1) == 0) && (SUB321(auVar3 >> 0xd7,0) & 1) == 0) &&
                (SUB321(auVar3 >> 0xdf,0) & 1) == 0) && (SUB321(auVar3 >> 0xe7,0) & 1) == 0) &&
              (SUB321(auVar3 >> 0xef,0) & 1) == 0) && (SUB321(auVar3 >> 0xf7,0) & 1) == 0) &&
             -1 < auVar3[0x1f]))) {
        pauVar5 = pauVar5 + 1;
      }
      for (; (pauVar5 != (undefined1 (*) [32])(param_1 + param_2) && (*(short *)*pauVar5 != 0));
          pauVar5 = (undefined1 (*) [32])(*pauVar5 + 2)) {
      }
      return (int)pauVar5 - (int)param_1 >> 1;
    }
    for (; (psVar6 != param_1 + param_2 && (*psVar6 != 0)); psVar6 = psVar6 + 1) {
    }
  }
  iVar7 = (int)psVar6 - (int)param_1;
LAB_1000fbe1:
  return iVar7 >> 1;
}



void FUN_1000fbeb(void)

{
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021e68,8);
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  FUN_1000ff12(*(int *)**(undefined4 **)(unaff_EBP + 0xc),
               **(int **)(*(undefined4 **)(unaff_EBP + 0xc))[1]);
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000fc2f();
  FUN_1000b926();
  return;
}



void FUN_1000fc2f(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000fc3b(void)

{
  int iVar1;
  int *piVar2;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021e88,8);
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  piVar2 = *(int **)(*(int *)**(undefined4 **)(unaff_EBP + 0xc) + 0x48);
  if (piVar2 != (int *)0x0) {
    LOCK();
    iVar1 = *piVar2;
    *piVar2 = iVar1 + -1;
    UNLOCK();
    if ((iVar1 + -1 == 0) && (piVar2 != &DAT_100234f8)) {
      FUN_1000ed63((int)piVar2);
    }
  }
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000fc90();
  FUN_1000b926();
  return;
}



void FUN_1000fc90(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000fc9c(void)

{
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021ea8,8);
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  FUN_1000ff12(*(int *)**(undefined4 **)(unaff_EBP + 0xc),0);
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000fcdb();
  FUN_1000b926();
  return;
}



void FUN_1000fcdb(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000fce7(void)

{
  int *piVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021e48,8);
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  piVar1 = *(int **)(*(int *)**(undefined4 **)(unaff_EBP + 0xc) + 0x48);
  LOCK();
  *piVar1 = *piVar1 + 1;
  UNLOCK();
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1000fd23();
  FUN_1000b926();
  return;
}



void FUN_1000fd23(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1000fd2f(void)

{
  FUN_1000fc3b();
  return;
}



void FUN_1000fd57(void)

{
  FUN_1000fbeb();
  return;
}



void FUN_1000fd7f(void)

{
  FUN_1000fc9c();
  return;
}



void FUN_1000fda7(void)

{
  FUN_1000fce7();
  return;
}



void __cdecl FUN_1000fdcf(undefined4 *param_1)

{
  param_1[6] = 1;
  *param_1 = &DAT_1001bb60;
  param_1[0xd4] = 1;
  param_1[0x12] = &DAT_100234f8;
  *(undefined2 *)(param_1 + 0x1b) = 0x43;
  *(undefined2 *)((int)param_1 + 0x172) = 0x43;
  param_1[0xd3] = 0;
  FUN_1000fda7();
  FUN_1000fd57();
  return;
}



void FUN_1000fe48(undefined4 *param_1)

{
  if (param_1 != (undefined4 *)0x0) {
    FUN_1000fe69(param_1);
    FUN_1000ed63((int)param_1);
  }
  return;
}



void __cdecl FUN_1000fe69(undefined4 *param_1)

{
  if ((undefined *)*param_1 != &DAT_1001bb60) {
    FUN_1000ed63((int)*param_1);
  }
  FUN_1000ed63(param_1[0xf]);
  FUN_1000ed63(param_1[0xc]);
  FUN_1000ed63(param_1[0xd]);
  FUN_1000ed63(param_1[0xe]);
  FUN_1000ed63(param_1[10]);
  FUN_1000ed63(param_1[0xb]);
  FUN_1000ed63(param_1[0x10]);
  FUN_1000ed63(param_1[0x11]);
  FUN_1000ed63(param_1[0xd8]);
  FUN_1000fd2f();
  FUN_1000fd7f();
  return;
}



void __cdecl FUN_1000ff12(int param_1,int param_2)

{
  undefined **ppuVar1;
  
  if (*(int *)(param_1 + 0x4c) != 0) {
    FUN_10012cf1(*(int *)(param_1 + 0x4c));
    ppuVar1 = *(undefined ***)(param_1 + 0x4c);
    if (((ppuVar1 != DAT_10023d94) && (ppuVar1 != &PTR_DAT_10023138)) &&
       (ppuVar1[3] == (undefined *)0x0)) {
      FUN_10012b25((int)ppuVar1);
    }
  }
  *(int *)(param_1 + 0x4c) = param_2;
  if (param_2 != 0) {
    FUN_10012aa8(param_2);
  }
  return;
}



void FUN_1000ff5d(void)

{
  undefined4 *puVar1;
  
  if ((DAT_1002308c != -1) &&
     (puVar1 = (undefined4 *)FUN_1001116c(DAT_1002308c), puVar1 != (undefined4 *)0x0)) {
    FUN_100111c2(DAT_1002308c,0);
    FUN_1000fe48(puVar1);
  }
  return;
}



undefined4 * FUN_1000ff89(void)

{
  code *pcVar1;
  undefined4 uVar2;
  undefined4 *puVar3;
  int iVar4;
  
  uVar2 = GetLastError();
  if ((DAT_1002308c != -1) &&
     (puVar3 = (undefined4 *)FUN_1001116c(DAT_1002308c), puVar3 != (undefined4 *)0x0)) {
LAB_1000fff4:
    SetLastError(uVar2);
    return puVar3;
  }
  puVar3 = (undefined4 *)FUN_1000ee88(1,0x364);
  if ((puVar3 == (undefined4 *)0x0) || (iVar4 = FUN_100111c2(DAT_1002308c,puVar3), iVar4 == 0)) {
    FUN_1000ed63((int)puVar3);
  }
  else {
    FUN_1000fdcf(puVar3);
    FUN_1000ed63(0);
    if (puVar3 != (undefined4 *)0x0) goto LAB_1000fff4;
  }
  SetLastError(uVar2);
  FUN_1000ee45();
  pcVar1 = (code *)swi(3);
  puVar3 = (undefined4 *)(*pcVar1)();
  return puVar3;
}



undefined4 * FUN_1001000d(void)

{
  undefined4 uVar1;
  undefined4 *puVar2;
  int iVar3;
  
  uVar1 = GetLastError();
  if ((DAT_1002308c != -1) &&
     (puVar2 = (undefined4 *)FUN_1001116c(DAT_1002308c), puVar2 != (undefined4 *)0x0)) {
LAB_10010083:
    SetLastError(uVar1);
    return puVar2;
  }
  puVar2 = (undefined4 *)FUN_1000ee88(1,0x364);
  if (puVar2 == (undefined4 *)0x0) {
    puVar2 = (undefined4 *)0x0;
  }
  else {
    iVar3 = FUN_100111c2(DAT_1002308c,puVar2);
    if (iVar3 != 0) {
      FUN_1000fdcf(puVar2);
      FUN_1000ed63(0);
      if (puVar2 != (undefined4 *)0x0) goto LAB_10010083;
      goto LAB_1001007a;
    }
  }
  FUN_1000ed63((int)puVar2);
LAB_1001007a:
  SetLastError(uVar1);
  return (undefined4 *)0x0;
}



undefined4 FUN_100100be(void)

{
  int iVar1;
  
  iVar1 = DAT_1002308c;
  if (DAT_1002308c != -1) {
    iVar1 = FUN_10011116(DAT_1002308c);
    DAT_1002308c = -1;
  }
  return CONCAT31((int3)((uint)iVar1 >> 8),1);
}



void __cdecl FUN_100100d8(int param_1,int *param_2)

{
  int iVar1;
  
  if ((*param_2 != DAT_10023d94) && ((*(uint *)(param_1 + 0x350) & DAT_1002371c) == 0)) {
    iVar1 = FUN_10012d72();
    *param_2 = iVar1;
  }
  return;
}



void __cdecl FUN_10010105(int param_1,int *param_2)

{
  int iVar1;
  
  if (((undefined *)*param_2 != PTR_DAT_10023718) &&
     ((*(uint *)(param_1 + 0x350) & DAT_1002371c) == 0)) {
    iVar1 = FUN_10011dea();
    *param_2 = iVar1;
  }
  return;
}



undefined4 __cdecl FUN_10010132(int *param_1)

{
  uint uVar1;
  undefined4 uStack_14;
  
  uVar1 = param_1[1];
  if ((uVar1 >> 0x14 & 0x7ff) == 0x7ff) {
    if (*param_1 == 0 && (uVar1 & 0xfffff) == 0) {
      uStack_14 = 1;
    }
    else if ((((uVar1 & 0x80000000) == 0) || (*param_1 != 0)) || ((uVar1 & 0xfffff) != 0x80000)) {
      if ((uVar1 & 0x80000) == 0) {
        uStack_14 = 3;
      }
      else {
        uStack_14 = 2;
      }
    }
    else {
      uStack_14 = 4;
    }
  }
  else {
    uStack_14 = 0;
  }
  return uStack_14;
}



undefined4 __cdecl FUN_1001019e(int param_1)

{
  uint uVar1;
  
  uVar1 = *(uint *)(param_1 + 4) & 0x80000000;
  return CONCAT31((int3)(uVar1 >> 8),uVar1 != 0);
}



int __cdecl
FUN_100101bc(int *param_1,undefined1 (*param_2) [16],undefined1 *param_3,char *param_4,int param_5,
            undefined1 *param_6,char param_7,int param_8,int *param_9)

{
  int *piVar1;
  undefined4 *puVar2;
  int iVar3;
  undefined1 (*pauVar4) [16];
  uint uVar5;
  int *piVar6;
  uint uVar7;
  uint extraout_ECX;
  uint extraout_ECX_00;
  uint extraout_ECX_01;
  int *piVar8;
  char *pcVar9;
  char *pcVar10;
  bool bVar11;
  ulonglong uVar12;
  undefined8 uVar13;
  int local_34;
  int local_30;
  char local_28;
  int local_24;
  int local_20;
  int *local_1c;
  uint local_14;
  uint local_10;
  int local_c;
  uint local_8;
  
  if ((int)param_6 < 0) {
    param_6 = (undefined1 *)0x0;
  }
  (*param_2)[0] = 0;
  FUN_1000ceb0(&local_34,param_9);
  if (param_3 <= param_6 + 0xb) {
    puVar2 = FUN_1000f661();
    iVar3 = 0x22;
    *puVar2 = 0x22;
    FUN_1000f38f();
    goto LAB_100104a6;
  }
  local_24 = *param_1;
  if (((uint)param_1[1] >> 0x14 & 0x7ff) == 0x7ff) {
    iVar3 = FUN_100104bf(param_1,*param_2,(uint)param_3,param_4,param_5,(int)param_6,'\0',param_8,
                         (int *)0x0);
    if (iVar3 == 0) {
      pauVar4 = FUN_100196f0(param_2,0x65);
      if (pauVar4 != (undefined1 (*) [16])0x0) {
        (*pauVar4)[0] = ((param_7 == '\0') - 1U & 0xe0) + 0x70;
        (*pauVar4)[3] = 0;
      }
      iVar3 = 0;
    }
    else {
      (*param_2)[0] = 0;
    }
    goto LAB_100104a6;
  }
  if ((param_1[1] & 0x80000000U) != 0) {
    (*param_2)[0] = 0x2d;
    param_2 = (undefined1 (*) [16])(*param_2 + 1);
  }
  local_10 = 0x3ff;
  iVar3 = ((param_7 == '\0') - 1 & 0xffffffe0) + 0x27;
  if ((param_1[1] & 0x7ff00000U) == 0) {
    (*param_2)[0] = 0x30;
    if (*param_1 == 0 && (param_1[1] & 0xfffffU) == 0) {
      local_10 = 0;
    }
    else {
      local_10 = 0x3fe;
    }
  }
  else {
    (*param_2)[0] = 0x31;
  }
  local_1c = (int *)(*param_2 + 1);
  piVar8 = (int *)(*param_2 + 2);
  if (param_6 == (undefined1 *)0x0) {
    *(char *)local_1c = '\0';
  }
  else {
    *(char *)local_1c = *(char *)**(undefined4 **)(local_30 + 0x88);
  }
  local_20 = iVar3;
  if (((param_1[1] & 0xfffffU) != 0) || (local_14 = 0, *param_1 != 0)) {
    local_8 = 0;
    local_c = 0x30;
    local_14 = 0xf0000;
    do {
      if ((int)param_6 < 1) break;
      uVar12 = FUN_10018a90((byte)local_c,param_1[1] & local_14 & 0xfffff);
      uVar5 = (uint)(ushort)((short)uVar12 + 0x30);
      if (0x39 < uVar5) {
        uVar5 = uVar5 + iVar3;
      }
      *(char *)piVar8 = (char)uVar5;
      piVar8 = (int *)((int)piVar8 + 1);
      local_8 = local_8 >> 4 | local_14 << 0x1c;
      local_14 = local_14 >> 4;
      local_c = local_c + -4;
      param_6 = param_6 + -1;
    } while (-1 < (short)local_c);
    if ((-1 < (short)local_c) &&
       (uVar12 = FUN_10018a90((byte)local_c,param_1[1] & local_14 & 0xfffff), piVar1 = piVar8,
       8 < (ushort)uVar12)) {
      while( true ) {
        piVar6 = (int *)((int)piVar1 + -1);
        if ((*(char *)piVar6 != 'f') && (*(char *)piVar6 != 'F')) break;
        *(char *)piVar6 = '0';
        piVar1 = piVar6;
      }
      if (piVar6 == local_1c) {
        *(char *)((int)piVar1 + -2) = *(char *)((int)piVar1 + -2) + '\x01';
      }
      else if (*(char *)piVar6 == '9') {
        *(char *)piVar6 = (char)local_20 + ':';
      }
      else {
        *(char *)piVar6 = *(char *)piVar6 + '\x01';
      }
    }
  }
  if (0 < (int)param_6) {
    FUN_1000c000(piVar8,0x30,param_6);
    piVar8 = (int *)((int)piVar8 + (int)param_6);
  }
  if ((char)*local_1c == '\0') {
    piVar8 = local_1c;
  }
  *(byte *)piVar8 = ((param_7 == '\0') - 1U & 0xe0) + 0x70;
  uVar12 = FUN_10018a90(0x34,param_1[1]);
  uVar5 = (uint)uVar12 & 0x7ff;
  uVar7 = uVar5 - local_10;
  uVar5 = -(uint)(uVar5 < local_10);
  if ((int)uVar5 < 0) {
    *(char *)((int)piVar8 + 1) = '-';
    bVar11 = uVar7 != 0;
    uVar7 = -uVar7;
    uVar5 = -(uVar5 + bVar11);
  }
  else {
    *(char *)((int)piVar8 + 1) = '+';
  }
  pcVar9 = (char *)((int)piVar8 + 2);
  *pcVar9 = '0';
  pcVar10 = pcVar9;
  if (-1 < (int)uVar5) {
    if (((int)uVar5 < 1) && (uVar7 < 1000)) {
LAB_10010459:
      if (((int)uVar5 < 0) || (((int)uVar5 < 1 && (uVar7 < 100)))) goto LAB_10010477;
    }
    else {
      uVar13 = FUN_100189b0(uVar7,uVar5,1000,0);
      local_20 = (int)((ulonglong)uVar13 >> 0x20);
      *pcVar9 = (char)uVar13 + '0';
      pcVar10 = (char *)((int)piVar8 + 3);
      uVar7 = extraout_ECX;
      if (pcVar10 == pcVar9) goto LAB_10010459;
    }
    uVar13 = FUN_100189b0(uVar7,uVar5,100,0);
    local_20 = (int)((ulonglong)uVar13 >> 0x20);
    *pcVar10 = (char)uVar13 + '0';
    pcVar10 = pcVar10 + 1;
    uVar7 = extraout_ECX_00;
  }
LAB_10010477:
  if ((pcVar10 != pcVar9) || ((-1 < (int)uVar5 && ((0 < (int)uVar5 || (9 < uVar7)))))) {
    uVar13 = FUN_100189b0(uVar7,uVar5,10,0);
    *pcVar10 = (char)uVar13 + '0';
    pcVar10 = pcVar10 + 1;
    uVar7 = extraout_ECX_01;
  }
  iVar3 = 0;
  *pcVar10 = (char)uVar7 + '0';
  pcVar10[1] = '\0';
LAB_100104a6:
  if (local_28 != '\0') {
    *(uint *)(local_34 + 0x350) = *(uint *)(local_34 + 0x350) & 0xfffffffd;
  }
  return iVar3;
}



void __cdecl
FUN_100104bf(int *param_1,undefined1 *param_2,uint param_3,char *param_4,int param_5,int param_6,
            char param_7,int param_8,int *param_9)

{
  int iVar1;
  uint uVar2;
  int local_10 [3];
  
  FUN_100133ce(*param_1,param_1[1],param_6 + 1,local_10,param_4,param_5);
  uVar2 = 0xffffffff;
  if (param_3 != 0xffffffff) {
    uVar2 = (param_3 - (local_10[0] == 0x2d)) - (uint)(0 < param_6);
  }
  iVar1 = FUN_10012e39((uint *)(param_2 + (uint)(0 < param_6) + (uint)(local_10[0] == 0x2d)),uVar2,
                       param_6 + 1,(int)local_10);
  if (iVar1 == 0) {
    FUN_1001055a(param_2,param_3,param_6,param_7,param_8,local_10,'\0',param_9);
  }
  else {
    *param_2 = 0;
  }
  return;
}



undefined4 __cdecl
FUN_1001055a(undefined1 *param_1,uint param_2,int param_3,char param_4,int param_5,int *param_6,
            char param_7,int *param_8)

{
  undefined4 *puVar1;
  int iVar2;
  int iVar3;
  undefined4 uVar4;
  undefined1 *puVar5;
  char *pcVar6;
  int local_14;
  int local_10;
  char local_8;
  
  iVar2 = param_3;
  if (param_3 < 1) {
    iVar2 = 0;
  }
  if (iVar2 + 9U < param_2) {
    FUN_1000ceb0(&local_14,param_8);
    if (param_7 != '\0') {
      FUN_100109c9(param_1,param_2,(uint *)(param_1 + (*param_6 == 0x2d)),(uint)(0 < param_3));
    }
    puVar5 = param_1;
    if (*param_6 == 0x2d) {
      *param_1 = 0x2d;
      puVar5 = param_1 + 1;
    }
    if (0 < param_3) {
      *puVar5 = puVar5[1];
      puVar5 = puVar5 + 1;
      *puVar5 = *(undefined1 *)**(undefined4 **)(local_10 + 0x88);
    }
    pcVar6 = puVar5 + (uint)(param_7 == '\0') + param_3;
    puVar5 = (undefined1 *)0xffffffff;
    if (param_2 != 0xffffffff) {
      puVar5 = param_1 + (param_2 - (int)pcVar6);
    }
    iVar2 = FUN_1000edeb(pcVar6,(int)puVar5,0x1001be48);
    if (iVar2 != 0) {
                    // WARNING: Subroutine does not return
      FUN_1000f39f();
    }
    if (param_4 != '\0') {
      *pcVar6 = 'E';
    }
    if (*(char *)param_6[2] != '0') {
      iVar2 = param_6[1] + -1;
      if (iVar2 < 0) {
        iVar2 = -iVar2;
        pcVar6[1] = '-';
      }
      if (99 < iVar2) {
        iVar3 = iVar2 / 100;
        iVar2 = iVar2 % 100;
        pcVar6[2] = pcVar6[2] + (char)iVar3;
      }
      if (9 < iVar2) {
        iVar3 = iVar2 / 10;
        iVar2 = iVar2 % 10;
        pcVar6[3] = pcVar6[3] + (char)iVar3;
      }
      pcVar6[4] = pcVar6[4] + (char)iVar2;
    }
    if ((param_5 == 2) && ((char)*(uint *)(pcVar6 + 2) == '0')) {
      FUN_10019170((uint *)(pcVar6 + 2),(uint *)(pcVar6 + 3),3);
    }
    if (local_8 != '\0') {
      *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
    }
    uVar4 = 0;
  }
  else {
    puVar1 = FUN_1000f661();
    uVar4 = 0x22;
    *puVar1 = 0x22;
    FUN_1000f38f();
  }
  return uVar4;
}



void __cdecl
FUN_100106a5(int *param_1,uint *param_2,int param_3,char *param_4,int param_5,undefined1 *param_6,
            int *param_7)

{
  int iVar1;
  uint uVar2;
  int local_10;
  int local_c;
  undefined4 uStack_8;
  
  local_10 = 0;
  local_c = 0;
  uStack_8 = 0;
  FUN_100133ce(*param_1,param_1[1],(int)param_6,&local_10,param_4,param_5);
  uVar2 = 0xffffffff;
  if (param_3 != -1) {
    uVar2 = param_3 - (uint)(local_10 == 0x2d);
  }
  iVar1 = FUN_10012e39((uint *)((uint)(local_10 == 0x2d) + (int)param_2),uVar2,
                       (int)(param_6 + local_c),(int)&local_10);
  if (iVar1 == 0) {
    FUN_10010732(param_2,param_3,param_6,&local_10,'\0',param_7);
  }
  else {
    *(undefined1 *)param_2 = 0;
  }
  return;
}



undefined4 __cdecl
FUN_10010732(uint *param_1,undefined4 param_2,undefined1 *param_3,int *param_4,char param_5,
            int *param_6)

{
  int iVar1;
  uint *puVar2;
  int local_14;
  int local_10;
  char local_8;
  
  FUN_1000ceb0(&local_14,param_6);
  if ((param_5 != '\0') && ((undefined1 *)(param_4[1] + -1) == param_3)) {
    *(undefined2 *)((undefined1 *)(param_4[1] + -1) + (*param_4 == 0x2d) + (int)param_1) = 0x30;
  }
  puVar2 = param_1;
  if (*param_4 == 0x2d) {
    *(undefined1 *)param_1 = 0x2d;
    puVar2 = (uint *)((int)param_1 + 1);
  }
  if (param_4[1] < 1) {
    FUN_100109c9(param_1,param_2,puVar2,1);
    *(undefined1 *)puVar2 = 0x30;
    puVar2 = (uint *)((int)puVar2 + 1);
  }
  else {
    puVar2 = (uint *)((int)puVar2 + param_4[1]);
  }
  if (0 < (int)param_3) {
    FUN_100109c9(param_1,param_2,puVar2,1);
    *(undefined1 *)puVar2 = *(undefined1 *)**(undefined4 **)(local_10 + 0x88);
    iVar1 = param_4[1];
    if (iVar1 < 0) {
      if ((param_5 != '\0') || (-iVar1 < (int)param_3)) {
        param_3 = (undefined1 *)-iVar1;
      }
      FUN_100109c9(param_1,param_2,(uint *)((int)puVar2 + 1),(int)param_3);
      FUN_1000c000((int *)((int)puVar2 + 1),0x30,param_3);
    }
  }
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return 0;
}



void __cdecl
FUN_10010809(int *param_1,uint *param_2,uint param_3,char *param_4,int param_5,undefined1 *param_6,
            char param_7,int param_8,int *param_9)

{
  uint *puVar1;
  uint uVar2;
  int iVar3;
  uint *puVar4;
  int local_14;
  int local_10;
  undefined4 uStack_c;
  int local_8;
  
  local_14 = 0;
  local_10 = 0;
  uStack_c = 0;
  FUN_100133ce(*param_1,param_1[1],(int)param_6,&local_14,param_4,param_5);
  local_8 = local_10 + -1;
  uVar2 = 0xffffffff;
  puVar1 = (uint *)((uint)(local_14 == 0x2d) + (int)param_2);
  if (param_3 != 0xffffffff) {
    uVar2 = param_3 - (local_14 == 0x2d);
  }
  iVar3 = FUN_10012e39(puVar1,uVar2,(int)param_6,(int)&local_14);
  if (iVar3 == 0) {
    iVar3 = local_10 + -1;
    if ((iVar3 < -4) || ((int)param_6 <= iVar3)) {
      FUN_1001055a((undefined1 *)param_2,param_3,(int)param_6,param_7,param_8,&local_14,'\x01',
                   param_9);
    }
    else {
      if (local_8 < iVar3) {
        do {
          puVar4 = puVar1;
          puVar1 = (uint *)((int)puVar4 + 1);
        } while ((char)*puVar4 != '\0');
        *(undefined1 *)((int)puVar4 + -1) = 0;
      }
      FUN_10010732(param_2,param_3,param_6,&local_14,'\x01',param_9);
    }
  }
  else {
    *(undefined1 *)param_2 = 0;
  }
  return;
}



void __cdecl FUN_100108d1(int param_1,byte param_2,char *param_3,uint param_4,char param_5)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  char *pcVar5;
  undefined *local_48 [4];
  undefined *local_38;
  undefined *local_34;
  undefined *local_30;
  undefined *local_2c;
  char *local_28;
  undefined *local_24;
  char *local_20;
  undefined *local_1c;
  char *local_18;
  undefined *local_14;
  char *local_10;
  undefined *local_c;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  if (param_4 < param_2 + 4) {
    *param_3 = '\0';
  }
  else {
    if (param_2 != 0) {
      *param_3 = '-';
      param_3 = param_3 + 1;
      param_4 = param_4 - 1;
      *param_3 = '\0';
    }
    local_28 = "NAN(SNAN)";
    local_48[0] = &DAT_1001be08;
    local_48[1] = &DAT_1001be08;
    local_48[2] = &DAT_1001be0c;
    local_48[3] = &DAT_1001be0c;
    local_20 = "nan(snan)";
    local_30 = &DAT_1001be14;
    uVar4 = (param_5 != '\0') - 1 & 2;
    local_2c = &DAT_1001be14;
    local_1c = &DAT_1001be14;
    local_c = &DAT_1001be14;
    local_18 = "NAN(IND)";
    local_38 = &DAT_1001be10;
    local_34 = &DAT_1001be10;
    local_24 = &DAT_1001be10;
    local_14 = &DAT_1001be10;
    local_10 = "nan(ind)";
    pcVar5 = local_48[param_1 * 4 + -4 + uVar4];
    pcVar1 = pcVar5 + 1;
    do {
      cVar2 = *pcVar5;
      pcVar5 = pcVar5 + 1;
    } while (cVar2 != '\0');
    iVar3 = FUN_1000edeb(param_3,param_4,
                         (int)local_48[((param_1 * 4 + -3) -
                                       (uint)((uint)((int)pcVar5 - (int)pcVar1) < param_4)) + uVar4]
                        );
    if (iVar3 != 0) {
                    // WARNING: Subroutine does not return
      FUN_1000f39f();
    }
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_100109c9(undefined4 param_1,undefined4 param_2,uint *param_3,int param_4)

{
  uint uVar1;
  uint *puVar2;
  
  if (param_4 != 0) {
    puVar2 = param_3;
    do {
      uVar1 = *puVar2;
      puVar2 = (uint *)((int)puVar2 + 1);
    } while ((char)uVar1 != '\0');
    FUN_10019170((uint *)((int)param_3 + param_4),param_3,
                 (uint)((int)puVar2 + (1 - ((int)param_3 + 1))));
  }
  return;
}



int __cdecl
FUN_100109fd(int *param_1,undefined1 (*param_2) [16],undefined1 *param_3,char *param_4,int param_5,
            int param_6,undefined1 *param_7,uint param_8,undefined4 param_9,int *param_10)

{
  undefined4 *puVar1;
  int iVar2;
  undefined4 uVar3;
  int iVar4;
  char local_8;
  
  if (param_2 == (undefined1 (*) [16])0x0) {
    puVar1 = FUN_1000f661();
    iVar2 = 0x16;
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  else if (((param_3 == (undefined1 *)0x0) || (param_4 == (char *)0x0)) || (param_5 == 0)) {
    puVar1 = FUN_1000f661();
    iVar2 = 0x16;
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  else {
    if (((param_6 == 0x41) || (param_6 == 0x45)) ||
       ((param_6 == 0x46 || (local_8 = '\0', param_6 == 0x47)))) {
      local_8 = '\x01';
    }
    if (((param_8 & 8) == 0) && (iVar2 = FUN_10010132(param_1), iVar2 != 0)) {
      uVar3 = FUN_1001019e((int)param_1);
      iVar2 = FUN_100108d1(iVar2,(byte)uVar3,(char *)param_2,(uint)param_3,local_8);
    }
    else {
      if ((param_8 & 0x10) == 0) {
        iVar2 = 2;
      }
      else {
        iVar2 = 3;
      }
      if (param_6 < 0x62) {
        if ((param_6 == 0x61) || (param_6 == 0x41)) {
          iVar2 = FUN_100101bc(param_1,param_2,param_3,param_4,param_5,param_7,local_8,iVar2,
                               param_10);
          return iVar2;
        }
        iVar4 = param_6 + -0x45;
      }
      else {
        iVar4 = param_6 + -0x65;
      }
      if (iVar4 == 0) {
        iVar2 = FUN_100104bf(param_1,*param_2,(uint)param_3,param_4,param_5,(int)param_7,local_8,
                             iVar2,param_10);
      }
      else if (iVar4 == 1) {
        iVar2 = FUN_100106a5(param_1,(uint *)param_2,(int)param_3,param_4,param_5,param_7,param_10);
      }
      else {
        iVar2 = FUN_10010809(param_1,(uint *)param_2,(uint)param_3,param_4,param_5,param_7,local_8,
                             iVar2,param_10);
      }
    }
  }
  return iVar2;
}



undefined4 __cdecl FUN_10010b47(int param_1)

{
  undefined4 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
    return 0xffffffff;
  }
  return *(undefined4 *)(param_1 + 0x10);
}



void __cdecl FUN_10010c81(int param_1)

{
  EnterCriticalSection(param_1 + 0x20);
  return;
}



void __cdecl FUN_10010c95(int param_1)

{
  LeaveCriticalSection(param_1 + 0x20);
  return;
}



bool FUN_10010ca9(void)

{
  return DAT_10023d84 == (DAT_10023004 | 1);
}



undefined4 FUN_10010cbe(void)

{
  undefined4 uVar1;
  
  uVar1 = DAT_10023d90;
  LOCK();
  DAT_10023d90 = 1;
  UNLOCK();
  return uVar1;
}



void __cdecl FUN_10010f4a(int param_1)

{
  EnterCriticalSection(&DAT_10023fa0 + param_1 * 0x18);
  return;
}



void __cdecl FUN_10010f92(int param_1)

{
  LeaveCriticalSection(&DAT_10023fa0 + param_1 * 0x18);
  return;
}



uint __cdecl FUN_10010fa9(int param_1,undefined4 param_2,int *param_3,int *param_4)

{
  uint *puVar1;
  uint uVar2;
  byte bVar3;
  uint uVar4;
  
  puVar1 = (uint *)(&DAT_10024130 + param_1 * 4);
  bVar3 = (byte)DAT_10023004 & 0x1f;
  uVar4 = (DAT_10023004 ^ *puVar1) >> bVar3 | (DAT_10023004 ^ *puVar1) << 0x20 - bVar3;
  if (uVar4 != 0xffffffff) {
    if (uVar4 != 0) {
      return uVar4;
    }
    for (; param_3 != param_4; param_3 = param_3 + 1) {
      uVar4 = FUN_10011045(*param_3);
      if (uVar4 != 0) goto LAB_10011001;
    }
    uVar4 = 0;
LAB_10011001:
    if ((uVar4 != 0) && (uVar4 = GetProcAddress(uVar4,param_2), uVar4 != 0)) {
      uVar2 = FUN_1000b32f(uVar4);
      LOCK();
      *puVar1 = uVar2;
      UNLOCK();
      return uVar4;
    }
    bVar3 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
    LOCK();
    *puVar1 = (0xffffffffU >> bVar3 | -1 << 0x20 - bVar3) ^ DAT_10023004;
    UNLOCK();
  }
  return 0;
}



uint __cdecl FUN_10011045(int param_1)

{
  uint *puVar1;
  uint uVar2;
  undefined *puVar3;
  uint uVar4;
  int iVar5;
  
  puVar1 = &DAT_100240e0 + param_1;
  uVar4 = *puVar1;
  if (uVar4 == 0) {
    puVar3 = (&PTR_u_api_ms_win_appmodel_runtime_l1_1_1001c318)[param_1];
    uVar4 = LoadLibraryExW(puVar3,0,0x800);
    if (uVar4 == 0) {
      iVar5 = GetLastError();
      if (iVar5 == 0x57) {
        uVar4 = LoadLibraryExW(puVar3,0,0);
      }
      else {
        uVar4 = 0;
      }
      if (uVar4 == 0) {
        LOCK();
        *puVar1 = 0xffffffff;
        UNLOCK();
        return 0;
      }
    }
    LOCK();
    uVar2 = *puVar1;
    *puVar1 = uVar4;
    UNLOCK();
    if (uVar2 != 0) {
      FreeLibrary(uVar4);
    }
  }
  else {
    uVar4 = -(uint)(uVar4 != 0xffffffff) & uVar4;
  }
  return uVar4;
}



void FUN_100110c0(undefined4 param_1)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(3,"FlsAlloc",(int *)&DAT_1001c7b8,(int *)&DAT_1001c7c0);
  if (pcVar2 == (code *)0x0) {
    TlsAlloc();
  }
  else {
    _guard_check_icall();
    (*pcVar2)(param_1);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_10011116(undefined4 param_1)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(4,"FlsFree",(int *)&DAT_1001c7c0,(int *)&DAT_1001c7c8);
  if (pcVar2 == (code *)0x0) {
    TlsFree(param_1);
  }
  else {
    _guard_check_icall();
    (*pcVar2)();
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_1001116c(undefined4 param_1)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(5,"FlsGetValue",(int *)&DAT_1001c7c8,(int *)&DAT_1001c7d0);
  if (pcVar2 == (code *)0x0) {
    TlsGetValue(param_1);
  }
  else {
    _guard_check_icall();
    (*pcVar2)();
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_100111c2(undefined4 param_1,undefined4 param_2)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(6,"FlsSetValue",(int *)&DAT_1001c7d0,(int *)&DAT_1001c7d8);
  if (pcVar2 == (code *)0x0) {
    TlsSetValue(param_1,param_2);
  }
  else {
    _guard_check_icall();
    (*pcVar2)();
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_1001121b(undefined4 param_1,undefined4 param_2,undefined4 param_3)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(0x14,"InitializeCriticalSectionEx",(int *)&DAT_1001c7f4,
                                (int *)&DAT_1001c7fc);
  if (pcVar2 == (code *)0x0) {
    InitializeCriticalSectionAndSpinCount(param_1,param_2);
  }
  else {
    _guard_check_icall();
    (*pcVar2)(param_1,param_2,param_3);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_1001127d(int param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                 undefined4 param_5,undefined4 param_6,undefined4 param_7,undefined4 param_8,
                 undefined4 param_9)

{
  uint uVar1;
  code *pcVar2;
  undefined4 uVar3;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(0x16,"LCMapStringEx",(int *)&DAT_1001c7fc,(int *)"LCMapStringEx");
  if (pcVar2 == (code *)0x0) {
    uVar3 = FUN_10011305(param_1,0);
    LCMapStringW(uVar3,param_2,param_3,param_4,param_5,param_6);
  }
  else {
    _guard_check_icall();
    (*pcVar2)(param_1,param_2,param_3,param_4,param_5,param_6,param_7,param_8,param_9);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void FUN_10011305(int param_1,undefined4 param_2)

{
  uint uVar1;
  code *pcVar2;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  pcVar2 = (code *)FUN_10010fa9(0x18,"LocaleNameToLCID",(int *)&DAT_1001c814,
                                (int *)"LocaleNameToLCID");
  if (pcVar2 == (code *)0x0) {
    FUN_10015195(param_1);
  }
  else {
    _guard_check_icall();
    (*pcVar2)(param_1,param_2);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



void __fastcall FUN_10011387(undefined4 param_1)

{
  code *pcVar1;
  int iVar2;
  undefined4 *puVar3;
  undefined4 uVar4;
  undefined4 local_c;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  local_c = param_1;
  if (DAT_100241b0 == 0) {
    pcVar1 = (code *)FUN_10010fa9(8,"GetCurrentPackageId",(int *)&DAT_1001c7d8,
                                  (int *)"GetCurrentPackageId");
    if (pcVar1 != (code *)0x0) {
      local_c = 0;
      puVar3 = &local_c;
      uVar4 = 0;
      _guard_check_icall();
      iVar2 = (*pcVar1)(puVar3,uVar4);
      if (iVar2 == 0x7a) {
        LOCK();
        DAT_100241b0 = 1;
        UNLOCK();
        goto LAB_10011400;
      }
    }
    LOCK();
    DAT_100241b0 = 2;
    UNLOCK();
  }
LAB_10011400:
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



undefined1 __cdecl FUN_1001140e(char param_1)

{
  int *piVar1;
  
  if (param_1 == '\0') {
    piVar1 = &DAT_100240e0;
    do {
      if (*piVar1 != 0) {
        if (*piVar1 != -1) {
          FreeLibrary(*piVar1);
        }
        *piVar1 = 0;
      }
      piVar1 = piVar1 + 1;
    } while (piVar1 != (int *)&DAT_10024130);
  }
  return 1;
}



uint __cdecl FUN_10011444(uint param_1,uint param_2)

{
  if (param_1 < param_2) {
    return 0xffffffff;
  }
  return (uint)(param_2 < param_1);
}



int __cdecl FUN_1001145c(int *param_1,int *param_2)

{
  char *pcVar1;
  char cVar2;
  int *piVar3;
  uint uVar4;
  undefined4 *puVar5;
  byte *pbVar6;
  int iVar7;
  int iVar8;
  char *pcVar9;
  int *piVar10;
  char *pcVar11;
  int *piVar12;
  int *local_24;
  int *local_20;
  undefined4 local_1c;
  int local_18;
  char *local_14;
  char *local_10;
  char *local_c;
  undefined4 local_8;
  
  if (param_2 == (int *)0x0) {
    puVar5 = FUN_1000f661();
    iVar7 = 0x16;
    *puVar5 = 0x16;
    FUN_1000f38f();
  }
  else {
    *param_2 = 0;
    local_24 = (int *)0x0;
    local_20 = (int *)0x0;
    local_1c = 0;
    iVar7 = *param_1;
    piVar12 = local_24;
    piVar3 = local_20;
    while (local_24 = piVar12, local_20 = piVar3, iVar7 != 0) {
      uVar4 = (uint)local_8 >> 0x18;
      local_8 = (char *)CONCAT13((char)uVar4,0x3f2a);
      pbVar6 = FUN_10015710((byte *)*param_1,(byte *)&local_8);
      if (pbVar6 == (byte *)0x0) {
        iVar7 = FUN_100115ec((char *)*param_1,0,0,&local_24);
      }
      else {
        iVar7 = FUN_10011682((byte *)*param_1,pbVar6,(int *)&local_24);
      }
      if (iVar7 != 0) goto LAB_100115ce;
      param_1 = param_1 + 1;
      piVar12 = local_24;
      piVar3 = local_20;
      iVar7 = *param_1;
    }
    local_c = (char *)0x0;
    local_8 = (char *)0x0;
    local_10 = (char *)(((int)piVar3 - (int)piVar12 >> 2) + 1);
    pcVar11 = (char *)(~-(uint)(piVar3 < piVar12) & ((int)piVar3 - (int)piVar12) + 3U >> 2);
    if (pcVar11 != (char *)0x0) {
      local_8 = (char *)0x0;
      piVar10 = piVar12;
      do {
        pcVar9 = (char *)*piVar10;
        pcVar1 = pcVar9 + 1;
        do {
          cVar2 = *pcVar9;
          pcVar9 = pcVar9 + 1;
        } while (cVar2 != '\0');
        local_8 = pcVar9 + (int)(local_8 + (1 - (int)pcVar1));
        piVar10 = piVar10 + 1;
        local_c = local_c + 1;
      } while (local_c != pcVar11);
    }
    iVar8 = FUN_1000e543((uint)local_10,(uint)local_8,1);
    if (iVar8 == 0) {
      iVar7 = -1;
    }
    else {
      local_10 = (char *)(iVar8 + (int)local_10 * 4);
      local_14 = local_10;
      if (piVar12 != piVar3) {
        local_18 = iVar8 - (int)piVar12;
        do {
          local_c = (char *)*piVar12;
          pcVar11 = local_c + 1;
          do {
            cVar2 = *local_c;
            local_c = local_c + 1;
          } while (cVar2 != '\0');
          local_c = local_c + (1 - (int)pcVar11);
          iVar7 = FUN_100156fb(local_10,(int)(local_14 + ((int)local_8 - (int)local_10)),*piVar12,
                               (int)local_c);
          if (iVar7 != 0) {
                    // WARNING: Subroutine does not return
            FUN_1000f39f();
          }
          *(char **)(local_18 + (int)piVar12) = local_10;
          piVar12 = piVar12 + 1;
          local_10 = local_10 + (int)local_c;
        } while (piVar12 != piVar3);
      }
      iVar7 = 0;
      *param_2 = iVar8;
    }
    FUN_1000ed63(0);
LAB_100115ce:
    FUN_10011806((int *)&local_24);
  }
  return iVar7;
}



int __cdecl FUN_100115ec(char *param_1,int param_2,int param_3,void *param_4)

{
  char cVar1;
  char *pcVar2;
  int iVar3;
  char *pcVar4;
  char *pcVar5;
  
  pcVar4 = param_1;
  do {
    cVar1 = *pcVar4;
    pcVar4 = pcVar4 + 1;
  } while (cVar1 != '\0');
  pcVar4 = pcVar4 + (1 - (int)(param_1 + 1));
  if ((char *)(-1 - param_3) < pcVar4) {
    iVar3 = 0xc;
  }
  else {
    pcVar5 = pcVar4 + param_3 + 1;
    pcVar2 = (char *)FUN_1000ee88((uint)pcVar5,1);
    if (param_3 != 0) {
      iVar3 = FUN_100156fb(pcVar2,(int)pcVar5,param_2,param_3);
      if (iVar3 != 0) goto LAB_10011675;
    }
    iVar3 = FUN_100156fb(pcVar2 + param_3,(int)pcVar5 - param_3,(int)param_1,(int)pcVar4);
    if (iVar3 != 0) {
LAB_10011675:
                    // WARNING: Subroutine does not return
      FUN_1000f39f();
    }
    iVar3 = FUN_1001182b(param_4,(int)pcVar2);
    FUN_1000ed63(0);
  }
  return iVar3;
}



void __cdecl FUN_10011682(byte *param_1,byte *param_2,int *param_3)

{
  byte bVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  int local_148 [11];
  char local_11c;
  char local_11b;
  char local_11a;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  for (; (((param_2 != param_1 && (bVar1 = *param_2, bVar1 != 0x2f)) && (bVar1 != 0x5c)) &&
         (bVar1 != 0x3a)); param_2 = (byte *)FUN_10015750(param_1,param_2)) {
  }
  bVar1 = *param_2;
  if ((bVar1 == 0x3a) && (param_2 != param_1 + 1)) {
    FUN_100115ec((char *)param_1,0,0,param_3);
  }
  else {
    if ((bVar1 == 0x2f) || ((bVar1 == 0x5c || (bVar1 == 0x3a)))) {
      bVar1 = 1;
    }
    else {
      bVar1 = 0;
    }
    FUN_1000c000(local_148,0,(undefined1 *)0x140);
    iVar2 = FindFirstFileExA(param_1,0,local_148,0,0,0);
    if (iVar2 == -1) {
      FUN_100115ec((char *)param_1,0,0,param_3);
    }
    else {
      iVar4 = param_3[1] - *param_3 >> 2;
      do {
        if (((local_11c != '.') ||
            ((local_11b != '\0' && ((local_11b != '.' || (local_11a != '\0')))))) &&
           (iVar3 = FUN_100115ec(&local_11c,(int)param_1,
                                 -(uint)bVar1 & (uint)(param_2 + (1 - (int)param_1)),param_3),
           iVar3 != 0)) goto LAB_10011752;
        iVar3 = FindNextFileA(iVar2,local_148);
      } while (iVar3 != 0);
      iVar3 = param_3[1] - *param_3 >> 2;
      if (iVar4 != iVar3) {
        FUN_100152b0((undefined1 *)(*param_3 + iVar4 * 4),iVar3 - iVar4,4,FUN_10011444);
      }
    }
LAB_10011752:
    if (iVar2 != -1) {
      FindClose(iVar2);
    }
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



void __fastcall FUN_10011806(int *param_1)

{
  int *piVar1;
  
  for (piVar1 = (int *)*param_1; piVar1 != (int *)param_1[1]; piVar1 = piVar1 + 1) {
    FUN_1000ed63(*piVar1);
  }
  FUN_1000ed63(*param_1);
  return;
}



int __thiscall FUN_1001182b(void *this,int param_1)

{
  int iVar1;
  
  iVar1 = FUN_10011860(this);
  if (iVar1 == 0) {
    **(int **)((int)this + 4) = param_1;
    *(int *)((int)this + 4) = *(int *)((int)this + 4) + 4;
    iVar1 = 0;
  }
  else {
    FUN_1000ed63(param_1);
  }
  return iVar1;
}



undefined4 __fastcall FUN_10011860(int *param_1)

{
  undefined4 uVar1;
  int iVar2;
  uint uVar3;
  
  if (param_1[1] == param_1[2]) {
    if (*param_1 == 0) {
      iVar2 = FUN_1000ee88(4,4);
      *param_1 = iVar2;
      FUN_1000ed63(0);
      iVar2 = *param_1;
      if (iVar2 != 0) {
        param_1[1] = iVar2;
        param_1[2] = iVar2 + 0x10;
        goto LAB_1001186e;
      }
    }
    else {
      uVar3 = param_1[2] - *param_1 >> 2;
      if (uVar3 < 0x80000000) {
        iVar2 = FUN_100121c1(*param_1,uVar3 * 2,4);
        if (iVar2 == 0) {
          uVar1 = 0xc;
        }
        else {
          *param_1 = iVar2;
          param_1[1] = iVar2 + uVar3 * 4;
          param_1[2] = iVar2 + uVar3 * 8;
          uVar1 = 0;
        }
        FUN_1000ed63(0);
        return uVar1;
      }
    }
    uVar1 = 0xc;
  }
  else {
LAB_1001186e:
    uVar1 = 0;
  }
  return uVar1;
}



void __cdecl FUN_100118e7(int *param_1,int *param_2)

{
  FUN_1001145c(param_1,param_2);
  return;
}



void FUN_100118f2(void)

{
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021f28,8);
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  FUN_1001195d(*(undefined4 **)(unaff_EBP + 0xc));
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_10011929();
  FUN_1000b926();
  return;
}



void FUN_10011929(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_10011935(void)

{
  FUN_100118f2();
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void __fastcall FUN_1001195d(undefined4 *param_1)

{
  int iVar1;
  
  _DAT_100241b8 = *(undefined4 *)(*(int *)(*(int *)*param_1 + 0x48) + 4);
  _DAT_100241bc = *(undefined4 *)(*(int *)(*(int *)*param_1 + 0x48) + 8);
  _DAT_100241b4 = *(undefined4 *)(*(int *)(*(int *)*param_1 + 0x48) + 0x21c);
  FUN_1001476a((uint *)&DAT_100241c0,(undefined1 *)0xc,
               (uint *)(*(int *)(*(int *)*param_1 + 0x48) + 0xc),(undefined1 *)0xc);
  FUN_1001476a((uint *)&DAT_100232f0,(undefined1 *)0x101,
               (uint *)(*(int *)(*(int *)*param_1 + 0x48) + 0x18),(undefined1 *)0x101);
  FUN_1001476a((uint *)&DAT_100233f8,(undefined1 *)0x100,
               (uint *)(*(int *)(*(int *)*param_1 + 0x48) + 0x119),(undefined1 *)0x100);
  LOCK();
  iVar1 = *(int *)PTR_DAT_10023718;
  *(int *)PTR_DAT_10023718 = iVar1 + -1;
  UNLOCK();
  if ((iVar1 + -1 == 0) && ((undefined4 *)PTR_DAT_10023718 != &DAT_100234f8)) {
    FUN_1000ed63((int)PTR_DAT_10023718);
  }
  PTR_DAT_10023718 = *(undefined **)(*(int *)*param_1 + 0x48);
  LOCK();
  **(int **)(*(int *)*param_1 + 0x48) = **(int **)(*(int *)*param_1 + 0x48) + 1;
  UNLOCK();
  return;
}



wchar_t * __cdecl FUN_10011a21(int param_1)

{
  if (param_1 == 0x3a4) {
    return L"ja-JP";
  }
  if (param_1 == 0x3a8) {
    return L"zh-CN";
  }
  if (param_1 == 0x3b5) {
    return L"ko-KR";
  }
  if (param_1 != 0x3b6) {
    return (wchar_t *)0x0;
  }
  return L"zh-TW";
}



int __cdecl FUN_10011a5f(int param_1)

{
  int local_14;
  int local_10;
  char local_8;
  
  FUN_1000ceb0(&local_14,(int *)0x0);
  DAT_100241cc = 0;
  if (param_1 == -2) {
    DAT_100241cc = 1;
    param_1 = GetOEMCP();
  }
  else if (param_1 == -3) {
    DAT_100241cc = 1;
    param_1 = GetACP();
  }
  else if (param_1 == -4) {
    DAT_100241cc = 1;
    param_1 = *(int *)(local_10 + 8);
  }
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return param_1;
}



void __cdecl FUN_10011ad2(int param_1)

{
  int iVar1;
  undefined1 *puVar2;
  int *piVar3;
  
  piVar3 = (int *)(param_1 + 0x18);
  FUN_1000c000(piVar3,0,(undefined1 *)0x101);
  *(undefined4 *)(param_1 + 4) = 0;
  *(undefined4 *)(param_1 + 8) = 0;
  *(undefined4 *)(param_1 + 0x21c) = 0;
  iVar1 = 0x101;
  *(undefined4 *)(param_1 + 0xc) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  *(undefined4 *)(param_1 + 0x14) = 0;
  do {
    *(undefined1 *)piVar3 = *(undefined1 *)(((int)&DAT_100234f8 - param_1) + (int)piVar3);
    piVar3 = (int *)((int)piVar3 + 1);
    iVar1 = iVar1 + -1;
  } while (iVar1 != 0);
  puVar2 = (undefined1 *)(param_1 + 0x119);
  iVar1 = 0x100;
  do {
    *puVar2 = puVar2[(int)&DAT_100234f8 - param_1];
    puVar2 = puVar2 + 1;
    iVar1 = iVar1 + -1;
  } while (iVar1 != 0);
  return;
}



void __cdecl FUN_10011b37(int param_1)

{
  byte bVar1;
  undefined1 uVar2;
  char cVar3;
  int iVar4;
  uint uVar5;
  byte *pbVar6;
  char *pcVar7;
  undefined1 local_71c [6];
  byte local_716;
  byte local_715 [13];
  ushort local_708 [512];
  undefined1 local_308 [256];
  undefined1 local_208 [256];
  char local_108 [256];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  iVar4 = GetCPInfo(*(undefined4 *)(param_1 + 4),local_71c);
  if (iVar4 == 0) {
    uVar5 = 0;
    do {
      pcVar7 = (char *)(param_1 + 0x119 + uVar5);
      if (pcVar7 + (-0x61 - (param_1 + 0x119)) + 0x20 < (char *)0x1a) {
        pbVar6 = (byte *)(param_1 + 0x19 + uVar5);
        *pbVar6 = *pbVar6 | 0x10;
        cVar3 = (char)uVar5 + ' ';
LAB_10011ca3:
        *pcVar7 = cVar3;
      }
      else {
        if (pcVar7 + (-0x61 - (param_1 + 0x119)) < (char *)0x1a) {
          pbVar6 = (byte *)(param_1 + uVar5 + 0x19);
          *pbVar6 = *pbVar6 | 0x20;
          cVar3 = (char)uVar5 + -0x20;
          goto LAB_10011ca3;
        }
        *pcVar7 = '\0';
      }
      uVar5 = uVar5 + 1;
    } while (uVar5 < 0x100);
  }
  else {
    uVar5 = 0;
    do {
      local_108[uVar5] = (char)uVar5;
      uVar5 = uVar5 + 1;
    } while (uVar5 < 0x100);
    pbVar6 = &local_716;
    local_108[0] = ' ';
    while (local_716 != 0) {
      bVar1 = pbVar6[1];
      for (uVar5 = (uint)local_716; (uVar5 <= bVar1 && (uVar5 < 0x100)); uVar5 = uVar5 + 1) {
        local_108[uVar5] = ' ';
      }
      pbVar6 = pbVar6 + 2;
      local_716 = *pbVar6;
    }
    FUN_10014d34((int *)0x0,1,local_108,0x100,local_708,*(int *)(param_1 + 4),0);
    FUN_10012a3d((int *)0x0,*(int *)(param_1 + 0x21c),0x100,local_108,0x100,local_208,0x100,
                 *(int *)(param_1 + 4),0);
    FUN_10012a3d((int *)0x0,*(int *)(param_1 + 0x21c),0x200,local_108,0x100,local_308,0x100,
                 *(int *)(param_1 + 4),0);
    uVar5 = 0;
    do {
      if ((local_708[uVar5] & 1) == 0) {
        if ((local_708[uVar5] & 2) != 0) {
          pbVar6 = (byte *)(param_1 + 0x19 + uVar5);
          *pbVar6 = *pbVar6 | 0x20;
          uVar2 = local_308[uVar5];
          goto LAB_10011c4a;
        }
        *(undefined1 *)(param_1 + 0x119 + uVar5) = 0;
      }
      else {
        pbVar6 = (byte *)(param_1 + 0x19 + uVar5);
        *pbVar6 = *pbVar6 | 0x10;
        uVar2 = local_208[uVar5];
LAB_10011c4a:
        *(undefined1 *)(param_1 + 0x119 + uVar5) = uVar2;
      }
      uVar5 = uVar5 + 1;
    } while (uVar5 < 0x100);
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



int __cdecl FUN_10011ccb(int param_1,char param_2)

{
  int *piVar1;
  undefined4 *puVar2;
  int iVar3;
  undefined4 *puVar4;
  int iVar5;
  undefined4 *puVar6;
  undefined4 *puVar7;
  
  puVar2 = FUN_1000ff89();
  FUN_10011dea();
  iVar3 = FUN_10011a5f(param_1);
  if (iVar3 == *(int *)(puVar2[0x12] + 4)) {
    return 0;
  }
  puVar4 = (undefined4 *)FUN_1000ed9d(0x220);
  if (puVar4 != (undefined4 *)0x0) {
    puVar7 = (undefined4 *)puVar2[0x12];
    puVar6 = puVar4;
    for (iVar5 = 0x88; iVar5 != 0; iVar5 = iVar5 + -1) {
      *puVar6 = *puVar7;
      puVar7 = puVar7 + 1;
      puVar6 = puVar6 + 1;
    }
    *puVar4 = 0;
    iVar3 = FUN_10011e8c(iVar3,(int)puVar4);
    if (iVar3 != -1) {
      if (param_2 == '\0') {
        FUN_10010cbe();
      }
      piVar1 = (int *)puVar2[0x12];
      LOCK();
      iVar5 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if ((iVar5 == 1) && ((undefined4 *)puVar2[0x12] != &DAT_100234f8)) {
        FUN_1000ed63(puVar2[0x12]);
      }
      *puVar4 = 1;
      puVar7 = (undefined4 *)0x0;
      puVar2[0x12] = puVar4;
      if ((((*(byte *)(puVar2 + 0xd4) & 2) == 0) && (((byte)DAT_1002371c & 1) == 0)) &&
         (FUN_10011935(), param_2 != '\0')) {
        PTR_DAT_100231f4 = PTR_DAT_10023718;
      }
      goto LAB_10011d42;
    }
    puVar2 = FUN_1000f661();
    *puVar2 = 0x16;
  }
  iVar3 = -1;
  puVar7 = puVar4;
LAB_10011d42:
  FUN_1000ed63((int)puVar7);
  return iVar3;
}



undefined4 FUN_10011dcc(void)

{
  int in_EAX;
  
  if (DAT_100241d0 == '\0') {
    in_EAX = FUN_10011ccb(-3,'\x01');
    DAT_100241d0 = '\x01';
  }
  return CONCAT31((int3)((uint)in_EAX >> 8),1);
}



void FUN_10011dea(void)

{
  int iVar1;
  undefined4 *puVar2;
  int unaff_EBP;
  int *piVar3;
  
  FUN_1000b8e0(&DAT_10021f08,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  puVar2 = FUN_1000ff89();
  if ((puVar2[0xd4] & DAT_1002371c) == 0) goto LAB_10011e21;
  if (puVar2[0x13] == 0) goto LAB_10011e21;
  piVar3 = (int *)puVar2[0x12];
  while (piVar3 == (int *)0x0) {
    FUN_1000ee45();
LAB_10011e21:
    FUN_10010f4a(5);
    *(undefined4 *)(unaff_EBP + -4) = 0;
    piVar3 = (int *)puVar2[0x12];
    *(int **)(unaff_EBP + -0x1c) = piVar3;
    if (piVar3 != (int *)PTR_DAT_10023718) {
      if (piVar3 != (int *)0x0) {
        LOCK();
        iVar1 = *piVar3;
        *piVar3 = iVar1 + -1;
        UNLOCK();
        if ((iVar1 + -1 == 0) && (piVar3 != &DAT_100234f8)) {
          FUN_1000ed63((int)piVar3);
        }
      }
      puVar2[0x12] = PTR_DAT_10023718;
      piVar3 = (int *)PTR_DAT_10023718;
      *(undefined **)(unaff_EBP + -0x1c) = PTR_DAT_10023718;
      LOCK();
      *piVar3 = *piVar3 + 1;
      UNLOCK();
    }
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
    FUN_10011e7b();
  }
  FUN_1000b926();
  return;
}



void FUN_10011e7b(void)

{
  FUN_10010f92(5);
  return;
}



void __cdecl FUN_10011e8c(int param_1,int param_2)

{
  byte *pbVar1;
  byte bVar2;
  undefined2 uVar3;
  uint uVar4;
  uint uVar5;
  int iVar6;
  byte *pbVar7;
  wchar_t *pwVar8;
  byte *pbVar9;
  undefined2 *puVar10;
  undefined2 *puVar11;
  uint uVar12;
  int local_20;
  uint local_1c;
  byte local_16 [14];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  uVar4 = FUN_10011a5f(param_1);
  if (uVar4 != 0) {
    uVar12 = 0;
    uVar5 = 0;
    local_20 = 0;
LAB_10011eca:
    if (*(uint *)((int)&DAT_10023200 + uVar5) != uVar4) goto code_r0x10011ed6;
    FUN_1000c000((int *)(param_2 + 0x18),0,(undefined1 *)0x101);
    pbVar7 = (byte *)(local_20 * 0x30 + 0x10023210);
    do {
      bVar2 = *pbVar7;
      pbVar9 = pbVar7;
      while ((bVar2 != 0 && (bVar2 = pbVar9[1], bVar2 != 0))) {
        for (uVar5 = (uint)*pbVar9; (uVar5 <= bVar2 && (uVar5 < 0x100)); uVar5 = uVar5 + 1) {
          pbVar1 = (byte *)(param_2 + 0x19 + uVar5);
          *pbVar1 = *pbVar1 | (&DAT_100231fc)[uVar12];
          bVar2 = pbVar9[1];
        }
        pbVar9 = pbVar9 + 2;
        bVar2 = *pbVar9;
      }
      uVar12 = uVar12 + 1;
      pbVar7 = pbVar7 + 8;
    } while (uVar12 < 4);
    *(uint *)(param_2 + 4) = uVar4;
    *(undefined4 *)(param_2 + 8) = 1;
    pwVar8 = FUN_10011a21(uVar4);
    *(wchar_t **)(param_2 + 0x21c) = pwVar8;
    puVar10 = (undefined2 *)(param_2 + 0xc);
    puVar11 = (undefined2 *)(local_20 * 0x30 + 0x10023204);
    iVar6 = 6;
    do {
      uVar3 = *puVar11;
      puVar11 = puVar11 + 1;
      *puVar10 = uVar3;
      puVar10 = puVar10 + 1;
      iVar6 = iVar6 + -1;
    } while (iVar6 != 0);
    goto LAB_10012063;
  }
  FUN_10011ad2(param_2);
LAB_1001206d:
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
code_r0x10011ed6:
  local_20 = local_20 + 1;
  uVar5 = uVar5 + 0x30;
  if (0xef < uVar5) goto code_r0x10011ee4;
  goto LAB_10011eca;
code_r0x10011ee4:
  if (((uVar4 != 65000) && (uVar4 != 0xfde9)) &&
     (iVar6 = IsValidCodePage(uVar4 & 0xffff), iVar6 != 0)) {
    iVar6 = GetCPInfo(uVar4,&local_1c);
    if (iVar6 == 0) {
      if (DAT_100241cc != 0) {
        FUN_10011ad2(param_2);
      }
    }
    else {
      FUN_1000c000((int *)(param_2 + 0x18),0,(undefined1 *)0x101);
      *(uint *)(param_2 + 4) = uVar4;
      *(undefined4 *)(param_2 + 0x21c) = 0;
      if (local_1c < 2) {
        *(undefined4 *)(param_2 + 8) = 0;
      }
      else {
        pbVar7 = local_16;
        while ((local_16[0] != 0 && (bVar2 = pbVar7[1], bVar2 != 0))) {
          for (uVar4 = (uint)*pbVar7; uVar4 <= bVar2; uVar4 = uVar4 + 1) {
            pbVar9 = (byte *)(param_2 + 0x19 + uVar4);
            *pbVar9 = *pbVar9 | 4;
          }
          pbVar7 = pbVar7 + 2;
          local_16[0] = *pbVar7;
        }
        pbVar7 = (byte *)(param_2 + 0x1a);
        iVar6 = 0xfe;
        do {
          *pbVar7 = *pbVar7 | 8;
          pbVar7 = pbVar7 + 1;
          iVar6 = iVar6 + -1;
        } while (iVar6 != 0);
        pwVar8 = FUN_10011a21(*(int *)(param_2 + 4));
        *(wchar_t **)(param_2 + 0x21c) = pwVar8;
        *(undefined4 *)(param_2 + 8) = 1;
      }
      *(undefined4 *)(param_2 + 0xc) = 0;
      *(undefined4 *)(param_2 + 0x10) = 0;
      *(undefined4 *)(param_2 + 0x14) = 0;
LAB_10012063:
      FUN_10011b37(param_2);
    }
  }
  goto LAB_1001206d;
}



undefined4 __cdecl FUN_1001207d(int *param_1,byte param_2,uint param_3,byte param_4)

{
  uint uVar1;
  undefined4 uVar2;
  int local_14;
  int *local_10;
  int local_c;
  char local_8;
  
  FUN_1000ceb0(&local_14,param_1);
  if ((*(byte *)(local_c + 0x19 + (uint)param_2) & param_4) == 0) {
    uVar2 = 0;
    if (param_3 == 0) {
      uVar1 = 0;
    }
    else {
      uVar1 = *(ushort *)(*local_10 + (uint)param_2 * 2) & param_3;
    }
    if (uVar1 == 0) goto LAB_100120bf;
  }
  uVar2 = 1;
LAB_100120bf:
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return uVar2;
}



void __cdecl FUN_100120d6(byte param_1)

{
  FUN_1001207d((int *)0x0,param_1,0,4);
  return;
}



short * __cdecl FUN_10012107(short *param_1)

{
  short sVar1;
  short *psVar2;
  
  sVar1 = *param_1;
  while (sVar1 != 0) {
    psVar2 = param_1;
    do {
      sVar1 = *psVar2;
      psVar2 = psVar2 + 1;
    } while (sVar1 != 0);
    param_1 = param_1 + ((int)psVar2 - (int)(param_1 + 1) >> 1) + 1;
    sVar1 = *param_1;
  }
  return param_1 + 1;
}



int FUN_1001213e(void)

{
  short *psVar1;
  short *psVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  
  psVar1 = (short *)GetEnvironmentStringsW();
  if (psVar1 != (short *)0x0) {
    psVar2 = FUN_10012107(psVar1);
    iVar5 = (int)psVar2 - (int)psVar1 >> 1;
    uVar3 = WideCharToMultiByte(0,0,psVar1,iVar5,0,0,0,0);
    if (uVar3 != 0) {
      iVar4 = FUN_1000ed9d(uVar3);
      if (iVar4 == 0) {
LAB_100121a0:
        iVar5 = 0;
      }
      else {
        iVar5 = WideCharToMultiByte(0,0,psVar1,iVar5,iVar4,uVar3,0,0);
        if (iVar5 == 0) goto LAB_100121a0;
        iVar5 = iVar4;
        iVar4 = 0;
      }
      FUN_1000ed63(iVar4);
      goto LAB_100121ad;
    }
  }
  iVar5 = 0;
LAB_100121ad:
  if (psVar1 != (short *)0x0) {
    FreeEnvironmentStringsW(psVar1);
  }
  return iVar5;
}



int __cdecl FUN_100121c1(int param_1,uint param_2,uint param_3)

{
  undefined4 *puVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  
  if ((param_2 == 0) || (param_3 <= 0xffffffe0 / param_2)) {
    if (param_1 == 0) {
      uVar3 = 0;
    }
    else {
      uVar3 = FUN_10015803(param_1);
    }
    uVar4 = param_2 * param_3;
    iVar2 = FUN_10015836(param_1,uVar4);
    if ((iVar2 != 0) && (uVar3 < uVar4)) {
      FUN_1000c000((int *)(iVar2 + uVar3),0,(undefined1 *)(uVar4 - uVar3));
    }
  }
  else {
    puVar1 = FUN_1000f661();
    *puVar1 = 0xc;
    iVar2 = 0;
  }
  return iVar2;
}



void __cdecl FUN_10012254(undefined4 *param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  code *pcVar2;
  char cVar3;
  uint uVar4;
  undefined4 *puVar5;
  undefined4 uVar6;
  
  uVar4 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  puVar5 = param_1;
  if (param_1 != param_2) {
    do {
      pcVar2 = (code *)*puVar5;
      if (pcVar2 != (code *)0x0) {
        _guard_check_icall();
        cVar3 = (*pcVar2)();
        if (cVar3 == '\0') break;
      }
      puVar5 = puVar5 + 2;
    } while (puVar5 != param_2);
    if ((puVar5 != param_2) && (puVar5 != param_1)) {
      puVar5 = puVar5 + -1;
      do {
        if ((puVar5[-1] != 0) && (pcVar2 = (code *)*puVar5, pcVar2 != (code *)0x0)) {
          uVar6 = 0;
          _guard_check_icall();
          (*pcVar2)(uVar6);
        }
        puVar1 = puVar5 + -1;
        puVar5 = puVar5 + -2;
      } while (puVar1 != param_1);
    }
  }
  FUN_1000ae71(uVar4 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_100122d7(undefined4 *param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  code *pcVar2;
  uint uVar3;
  undefined4 *puVar4;
  undefined4 uVar5;
  
  uVar3 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  if (param_1 != param_2) {
    puVar4 = param_2 + -1;
    do {
      pcVar2 = (code *)*puVar4;
      if (pcVar2 != (code *)0x0) {
        uVar5 = 0;
        _guard_check_icall();
        (*pcVar2)(uVar5);
      }
      puVar1 = puVar4 + -1;
      puVar4 = puVar4 + -2;
    } while (puVar1 != param_1);
  }
  FUN_1000ae71(uVar3 ^ (uint)&stack0xfffffffc);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_10012324(void)

{
  byte bVar1;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021f68,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  FUN_10010f4a(**(int **)(unaff_EBP + 8));
  *(undefined4 *)(unaff_EBP + -4) = 0;
  bVar1 = (byte)DAT_10023004 & 0x1f;
  *(uint *)(unaff_EBP + -0x1c) =
       (DAT_10023004 ^ _DAT_100241f8) >> bVar1 | (DAT_10023004 ^ _DAT_100241f8) << 0x20 - bVar1;
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_10012372();
  FUN_1000b926();
  return;
}



void FUN_10012372(void)

{
  int unaff_EBP;
  
  FUN_10010f92(**(int **)(unaff_EBP + 0x10));
  return;
}



void FUN_1001237e(void)

{
  FUN_10012324();
  return;
}



undefined * __cdecl FUN_100123a6(int param_1)

{
  if (param_1 == 2) {
    return &DAT_100241f0;
  }
  if (param_1 != 6) {
    if (param_1 == 0xf) {
      return &DAT_100241fc;
    }
    if (param_1 == 0x15) {
      return &DAT_100241f4;
    }
    if (param_1 != 0x16) {
      return (undefined *)0x0;
    }
  }
  return &DAT_100241f8;
}



int __cdecl FUN_100123e8(int param_1,int param_2)

{
  int iVar1;
  
  iVar1 = param_2 + 0x90;
  while( true ) {
    if (param_2 == iVar1) {
      return 0;
    }
    if (*(int *)(param_2 + 4) == param_1) break;
    param_2 = param_2 + 0xc;
  }
  return param_2;
}



void FUN_10012410(void)

{
  FUN_1001237e();
  return;
}



void __cdecl FUN_10012427(undefined4 param_1)

{
  FUN_1000e772(&DAT_100241f0,param_1);
  FUN_1000e772(&DAT_100241f4,param_1);
  FUN_1000e772(&DAT_100241f8,param_1);
  FUN_1000e772(&DAT_100241fc,param_1);
  return;
}



int FUN_10012462(void)

{
  undefined4 *puVar1;
  
  puVar1 = FUN_1000ff89();
  return (int)(puVar1 + 2);
}



void FUN_1001246b(void)

{
  int iVar1;
  undefined *puVar2;
  int iVar3;
  undefined4 *puVar4;
  int iVar5;
  char extraout_CL;
  char cVar6;
  byte bVar7;
  char cVar8;
  uint uVar9;
  int *piVar10;
  int unaff_EBP;
  bool bVar11;
  undefined4 uVar12;
  undefined4 uVar13;
  
  FUN_10018910(&DAT_10021f48,0x2c);
  piVar10 = (int *)0x0;
  *(undefined4 *)(unaff_EBP + -0x2c) = 0;
  *(undefined4 *)(unaff_EBP + -0x34) = 0;
  *(undefined1 *)(unaff_EBP + -0x1d) = 1;
  iVar1 = *(int *)(unaff_EBP + 8);
  if (8 < iVar1) {
    if (iVar1 == 0xb) goto LAB_100124c5;
    if ((iVar1 == 0xf) || ((0x14 < iVar1 && (iVar1 < 0x17)))) goto LAB_100124ba;
LAB_100124f0:
    puVar4 = FUN_1000f661();
    *puVar4 = 0x16;
    FUN_1000f38f();
    goto LAB_1001266d;
  }
  if (iVar1 == 8) {
LAB_100124c5:
    piVar10 = FUN_1001000d();
    *(int **)(unaff_EBP + -0x2c) = piVar10;
    if (piVar10 == (int *)0x0) goto LAB_1001266d;
    iVar3 = FUN_100123e8(iVar1,*piVar10);
    if (iVar3 == 0) goto LAB_100124f0;
    puVar2 = (undefined *)(iVar3 + 8);
    cVar8 = '\0';
    *(undefined1 *)(unaff_EBP + -0x1d) = 0;
  }
  else {
    if (iVar1 != 2) {
      if (iVar1 == 4) goto LAB_100124c5;
      if (iVar1 != 6) goto LAB_100124f0;
    }
LAB_100124ba:
    puVar2 = FUN_100123a6(iVar1);
    cVar8 = extraout_CL;
  }
  *(undefined **)(unaff_EBP + -0x28) = puVar2;
  *(undefined4 *)(unaff_EBP + -0x30) = 0;
  cVar6 = '\0';
  if (cVar8 != '\0') {
    FUN_10010f4a(3);
    cVar6 = *(char *)(unaff_EBP + -0x1d);
  }
  *(undefined4 *)(unaff_EBP + -0x24) = 0;
  *(undefined1 *)(unaff_EBP + -0x1e) = 0;
  *(undefined4 *)(unaff_EBP + -4) = 0;
  if (cVar6 == '\0') {
    uVar9 = **(uint **)(unaff_EBP + -0x28);
    cVar8 = '\0';
  }
  else {
    bVar7 = (byte)DAT_10023004 & 0x1f;
    uVar9 = DAT_10023004 ^ **(uint **)(unaff_EBP + -0x28);
    uVar9 = uVar9 >> bVar7 | uVar9 << 0x20 - bVar7;
    cVar8 = *(char *)(unaff_EBP + -0x1d);
  }
  *(uint *)(unaff_EBP + -0x24) = uVar9;
  bVar11 = uVar9 == 1;
  *(uint *)(unaff_EBP + -0x38) = (uint)bVar11;
  *(bool *)(unaff_EBP + -0x1e) = bVar11;
  if (!bVar11) {
    if (uVar9 == 0) {
      if (cVar8 != '\0') {
        FUN_10010f92(3);
      }
      FUN_1000e28e();
    }
    if (((iVar1 == 8) || (iVar1 == 0xb)) || (iVar1 == 4)) {
      *(int *)(unaff_EBP + -0x30) = piVar10[1];
      piVar10[1] = 0;
      if (iVar1 == 8) {
        puVar4 = (undefined4 *)FUN_10012462();
        *(undefined4 *)(unaff_EBP + -0x34) = *puVar4;
        puVar4 = (undefined4 *)FUN_10012462();
        *puVar4 = 0x8c;
        goto LAB_100125ac;
      }
    }
    else {
LAB_100125ac:
      if (iVar1 == 8) {
        iVar3 = *piVar10;
        for (iVar5 = iVar3 + 0x24; *(int *)(unaff_EBP + -0x3c) = iVar5, iVar5 != iVar3 + 0x90;
            iVar5 = iVar5 + 0xc) {
          *(undefined4 *)(iVar5 + 8) = 0;
        }
        goto LAB_100125ee;
      }
    }
    bVar7 = 0x20 - ((byte)DAT_10023004 & 0x1f) & 0x1f;
    **(uint **)(unaff_EBP + -0x28) = (0U >> bVar7 | 0 << 0x20 - bVar7) ^ DAT_10023004;
  }
LAB_100125ee:
  *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
  FUN_1001262b();
  if (*(char *)(unaff_EBP + -0x38) == '\0') {
    if (iVar1 == 8) {
      puVar4 = FUN_1000ff89();
      uVar13 = puVar4[2];
      uVar12 = 8;
      _guard_check_icall();
      (**(code **)(unaff_EBP + -0x24))(uVar12,uVar13);
    }
    else {
      iVar3 = iVar1;
      _guard_check_icall();
      (**(code **)(unaff_EBP + -0x24))(iVar3);
      if ((iVar1 != 0xb) && (iVar1 != 4)) goto LAB_1001266d;
    }
    piVar10[1] = *(int *)(unaff_EBP + -0x30);
    if (iVar1 == 8) {
      puVar4 = FUN_1000ff89();
      puVar4[2] = *(undefined4 *)(unaff_EBP + -0x34);
    }
  }
LAB_1001266d:
  FUN_10018959();
  return;
}



void FUN_1001262b(void)

{
  int unaff_EBP;
  
  if (*(char *)(unaff_EBP + -0x1d) != '\0') {
    FUN_10010f92(3);
  }
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

bool FUN_10012673(void)

{
  byte bVar1;
  
  bVar1 = (byte)DAT_10023004 & 0x1f;
  return (DAT_10023004 ^ _DAT_10024200) >> bVar1 != 0 ||
         (DAT_10023004 ^ _DAT_10024200) << 0x20 - bVar1 != 0;
}



void __cdecl FUN_1001268c(undefined4 param_1)

{
  FUN_1000e772(&DAT_10024200,param_1);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void __cdecl FUN_100126a0(undefined4 param_1)

{
  uint uVar1;
  byte bVar2;
  code *pcVar3;
  
  uVar1 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  bVar2 = (byte)DAT_10023004 & 0x1f;
  pcVar3 = (code *)((DAT_10023004 ^ _DAT_10024200) >> bVar2 |
                   (DAT_10023004 ^ _DAT_10024200) << 0x20 - bVar2);
  if (pcVar3 != (code *)0x0) {
    _guard_check_icall();
    (*pcVar3)(param_1);
  }
  FUN_1000ae71(uVar1 ^ (uint)&stack0xfffffffc);
  return;
}



undefined4 FUN_100126e9(void)

{
  return DAT_10024204;
}



undefined4 FUN_100126ef(void)

{
  undefined4 *puVar1;
  undefined4 *local_8;
  
  puVar1 = FUN_1000ff89();
  local_8 = (undefined4 *)puVar1[0x13];
  FUN_100100d8((int)puVar1,(int *)&local_8);
  return *local_8;
}



void __cdecl FUN_10012715(int param_1,undefined4 param_2,int *param_3)

{
  ushort uVar1;
  undefined2 extraout_var;
  int iVar2;
  undefined4 uVar3;
  byte bVar4;
  int local_24;
  int local_20 [2];
  char local_18;
  byte local_14;
  byte local_13;
  undefined1 local_12;
  undefined4 local_10;
  undefined2 local_c;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  FUN_1000ceb0(&local_24,param_3);
  if (0x100 < param_1 + 1U) {
    bVar4 = (byte)((uint)param_1 >> 8);
    uVar1 = FUN_100127e7(bVar4,local_20);
    if (CONCAT22(extraout_var,uVar1) == 0) {
      local_13 = 0;
      uVar3 = 1;
      local_14 = (byte)param_1;
    }
    else {
      local_12 = 0;
      uVar3 = 2;
      local_14 = bVar4;
      local_13 = (byte)param_1;
    }
    local_10 = 0;
    local_c = 0;
    iVar2 = FUN_10014d34(local_20,1,&local_14,uVar3,&local_10,*(int *)(local_20[0] + 8),1);
    if (iVar2 == 0) {
      if (local_18 != '\0') {
        *(uint *)(local_24 + 0x350) = *(uint *)(local_24 + 0x350) & 0xfffffffd;
      }
      goto LAB_100127d8;
    }
  }
  if (local_18 != '\0') {
    *(uint *)(local_24 + 0x350) = *(uint *)(local_24 + 0x350) & 0xfffffffd;
  }
LAB_100127d8:
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



ushort __cdecl FUN_100127e7(byte param_1,int *param_2)

{
  ushort uVar1;
  int local_14;
  int *local_10;
  char local_8;
  
  FUN_1000ceb0(&local_14,param_2);
  uVar1 = *(ushort *)(*local_10 + (uint)param_1 * 2);
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return uVar1 & 0x8000;
}



// WARNING: Function: __alloca_probe_16 replaced with injection: alloca_probe

void __cdecl
FUN_10012820(int *param_1,int param_2,uint param_3,char *param_4,int param_5,undefined4 param_6,
            int param_7,int param_8,int param_9)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int *piVar5;
  int *piVar6;
  int *piVar7;
  int iStack_30;
  int iStack_2c;
  char *pcStack_28;
  int iStack_24;
  
  uVar2 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  iVar4 = param_5;
  if (0 < param_5) {
    iStack_24 = 0x10012844;
    iVar3 = FUN_1001589f(param_4,param_5);
    iVar4 = iVar3 + 1;
    if (param_5 <= iVar3) {
      iVar4 = iVar3;
    }
  }
  if (param_8 == 0) {
    param_8 = *(int *)(*param_1 + 8);
  }
  pcStack_28 = param_4;
  iStack_2c = (uint)(param_9 != 0) * 8 + 1;
  iStack_30 = param_8;
  iStack_24 = iVar4;
  iVar3 = MultiByteToWideChar();
  if (iVar3 == 0) goto LAB_10012a18;
  uVar1 = iVar3 * 2;
  if ((uVar1 + 8 & -(uint)(uVar1 < uVar1 + 8)) == 0) {
    piVar6 = (undefined4 *)0x0;
LAB_100128ed:
    if (((piVar6 != (undefined4 *)0x0) &&
        (iVar4 = MultiByteToWideChar(param_8,1,param_4,iVar4,piVar6,iVar3), iVar4 != 0)) &&
       (iVar4 = FUN_1001127d(param_2,param_3,piVar6,iVar3,0,0,0,0,0), iVar4 != 0)) {
      if ((param_3 & 0x400) == 0) {
        uVar1 = iVar4 * 2;
        if ((uVar1 + 8 & -(uint)(uVar1 < uVar1 + 8)) == 0) {
          piVar7 = (undefined4 *)0x0;
LAB_100129ca:
          if ((piVar7 != (undefined4 *)0x0) &&
             (iVar3 = FUN_1001127d(param_2,param_3,piVar6,iVar3,piVar7,iVar4,0,0,0), iVar3 != 0)) {
            if (param_7 == 0) {
              param_7 = 0;
              param_6 = 0;
            }
            iVar4 = WideCharToMultiByte(param_8,0,piVar7,iVar4,param_6,param_7,0,0);
            if (iVar4 != 0) {
              FUN_10012a88((int)piVar7);
              goto LAB_10012a0f;
            }
          }
        }
        else if ((-(uint)(uVar1 < uVar1 + 8) & uVar1 + 8) < 0x401) {
          piVar5 = &iStack_30;
          piVar7 = &iStack_30;
          if (&stack0x00000000 != (undefined1 *)0x30) {
            iStack_30 = 0xcccc;
LAB_100129c3:
            piVar7 = piVar5 + 2;
            goto LAB_100129ca;
          }
        }
        else {
          piVar5 = (int *)FUN_1000ed9d(-(uint)(uVar1 < uVar1 + 8) & uVar1 + 8);
          piVar7 = (undefined4 *)0x0;
          if (piVar5 != (undefined4 *)0x0) {
            *piVar5 = 0xdddd;
            goto LAB_100129c3;
          }
        }
        FUN_10012a88((int)piVar7);
      }
      else if ((param_7 != 0) && (iVar4 <= param_7)) {
        FUN_1001127d(param_2,param_3,piVar6,iVar3,param_6,param_7,0,0,0);
      }
    }
  }
  else if ((-(uint)(uVar1 < uVar1 + 8) & uVar1 + 8) < 0x401) {
    piVar7 = &iStack_30;
    piVar6 = &iStack_30;
    if (&stack0x00000000 != (undefined1 *)0x30) {
      iStack_30 = 0xcccc;
LAB_100128e6:
      piVar6 = piVar7 + 2;
      goto LAB_100128ed;
    }
  }
  else {
    piVar7 = (int *)FUN_1000ed9d(-(uint)(uVar1 < uVar1 + 8) & uVar1 + 8);
    piVar6 = (undefined4 *)0x0;
    if (piVar7 != (undefined4 *)0x0) {
      *piVar7 = 0xdddd;
      goto LAB_100128e6;
    }
  }
LAB_10012a0f:
  FUN_10012a88((int)piVar6);
LAB_10012a18:
  FUN_1000ae71(uVar2 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl
FUN_10012a3d(int *param_1,int param_2,uint param_3,char *param_4,int param_5,undefined4 param_6,
            int param_7,int param_8,int param_9)

{
  int local_14;
  int local_10 [2];
  char local_8;
  
  FUN_1000ceb0(&local_14,param_1);
  FUN_10012820(local_10,param_2,param_3,param_4,param_5,param_6,param_7,param_8,param_9);
  if (local_8 != '\0') {
    *(uint *)(local_14 + 0x350) = *(uint *)(local_14 + 0x350) & 0xfffffffd;
  }
  return;
}



void __cdecl FUN_10012a88(int param_1)

{
  if ((param_1 != 0) && (*(int *)(param_1 + -8) == 0xdddd)) {
    FUN_1000ed63(param_1 + -8);
  }
  return;
}



void __cdecl FUN_10012aa8(int param_1)

{
  int *piVar1;
  undefined4 *puVar2;
  int iVar3;
  
  LOCK();
  *(int *)(param_1 + 0xc) = *(int *)(param_1 + 0xc) + 1;
  UNLOCK();
  piVar1 = *(int **)(param_1 + 0x7c);
  if (piVar1 != (int *)0x0) {
    LOCK();
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  piVar1 = *(int **)(param_1 + 0x84);
  if (piVar1 != (int *)0x0) {
    LOCK();
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  piVar1 = *(int **)(param_1 + 0x80);
  if (piVar1 != (int *)0x0) {
    LOCK();
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  piVar1 = *(int **)(param_1 + 0x8c);
  if (piVar1 != (int *)0x0) {
    LOCK();
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  puVar2 = (undefined4 *)(param_1 + 0x28);
  iVar3 = 6;
  do {
    if (((undefined *)puVar2[-2] != &DAT_100231f8) &&
       (piVar1 = (int *)*puVar2, piVar1 != (int *)0x0)) {
      LOCK();
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    if ((puVar2[-3] != 0) && (piVar1 = (int *)puVar2[-1], piVar1 != (int *)0x0)) {
      LOCK();
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    puVar2 = puVar2 + 4;
    iVar3 = iVar3 + -1;
  } while (iVar3 != 0);
  FUN_10012c6f(*(undefined ***)(param_1 + 0x9c));
  return;
}



void __cdecl FUN_10012b25(int param_1)

{
  int *piVar1;
  int *piVar2;
  int *piVar3;
  int local_8;
  
  if ((((*(undefined ***)(param_1 + 0x88) != (undefined **)0x0) &&
       (*(undefined ***)(param_1 + 0x88) != &PTR_DAT_10023728)) &&
      (*(int **)(param_1 + 0x7c) != (int *)0x0)) && (**(int **)(param_1 + 0x7c) == 0)) {
    piVar3 = *(int **)(param_1 + 0x84);
    if ((piVar3 != (int *)0x0) && (*piVar3 == 0)) {
      FUN_1000ed63((int)piVar3);
      FUN_10014aad(*(int *)(param_1 + 0x88));
    }
    piVar3 = *(int **)(param_1 + 0x80);
    if ((piVar3 != (int *)0x0) && (*piVar3 == 0)) {
      FUN_1000ed63((int)piVar3);
      FUN_10014bab(*(int **)(param_1 + 0x88));
    }
    FUN_1000ed63(*(int *)(param_1 + 0x7c));
    FUN_1000ed63(*(int *)(param_1 + 0x88));
  }
  if ((*(int **)(param_1 + 0x8c) != (int *)0x0) && (**(int **)(param_1 + 0x8c) == 0)) {
    FUN_1000ed63(*(int *)(param_1 + 0x90) + -0xfe);
    FUN_1000ed63(*(int *)(param_1 + 0x94) + -0x80);
    FUN_1000ed63(*(int *)(param_1 + 0x98) + -0x80);
    FUN_1000ed63(*(int *)(param_1 + 0x8c));
  }
  FUN_10012c98(*(undefined ***)(param_1 + 0x9c));
  piVar2 = (int *)(param_1 + 0xa0);
  local_8 = 6;
  piVar3 = (int *)(param_1 + 0x28);
  do {
    if ((((undefined *)piVar3[-2] != &DAT_100231f8) &&
        (piVar1 = (int *)*piVar3, piVar1 != (int *)0x0)) && (*piVar1 == 0)) {
      FUN_1000ed63((int)piVar1);
      FUN_1000ed63(*piVar2);
    }
    if (((piVar3[-3] != 0) && (piVar1 = (int *)piVar3[-1], piVar1 != (int *)0x0)) && (*piVar1 == 0))
    {
      FUN_1000ed63((int)piVar1);
    }
    piVar2 = piVar2 + 1;
    piVar3 = piVar3 + 4;
    local_8 = local_8 + -1;
  } while (local_8 != 0);
  FUN_1000ed63(param_1);
  return;
}



undefined * __cdecl FUN_10012c6f(undefined **param_1)

{
  undefined **ppuVar1;
  undefined *puVar2;
  
  if ((param_1 != (undefined **)0x0) && (param_1 != &PTR_DAT_1001c1b0)) {
    LOCK();
    ppuVar1 = param_1 + 0x2c;
    puVar2 = *ppuVar1;
    *ppuVar1 = *ppuVar1 + 1;
    UNLOCK();
    return puVar2 + 1;
  }
  return (undefined *)0x7fffffff;
}



void __cdecl FUN_10012c98(undefined **param_1)

{
  if (((param_1 != (undefined **)0x0) && (param_1 != &PTR_DAT_1001c1b0)) &&
     (param_1[0x2c] == (undefined *)0x0)) {
    FUN_10014c50(param_1);
    FUN_1000ed63((int)param_1);
  }
  return;
}



undefined * __cdecl FUN_10012cc8(undefined **param_1)

{
  undefined **ppuVar1;
  undefined *puVar2;
  
  if ((param_1 != (undefined **)0x0) && (param_1 != &PTR_DAT_1001c1b0)) {
    LOCK();
    ppuVar1 = param_1 + 0x2c;
    puVar2 = *ppuVar1;
    *ppuVar1 = *ppuVar1 + -1;
    UNLOCK();
    return puVar2 + -1;
  }
  return (undefined *)0x7fffffff;
}



void __cdecl FUN_10012cf1(int param_1)

{
  int *piVar1;
  undefined4 *puVar2;
  int iVar3;
  
  if (param_1 != 0) {
    LOCK();
    *(int *)(param_1 + 0xc) = *(int *)(param_1 + 0xc) + -1;
    UNLOCK();
    piVar1 = *(int **)(param_1 + 0x7c);
    if (piVar1 != (int *)0x0) {
      LOCK();
      *piVar1 = *piVar1 + -1;
      UNLOCK();
    }
    piVar1 = *(int **)(param_1 + 0x84);
    if (piVar1 != (int *)0x0) {
      LOCK();
      *piVar1 = *piVar1 + -1;
      UNLOCK();
    }
    piVar1 = *(int **)(param_1 + 0x80);
    if (piVar1 != (int *)0x0) {
      LOCK();
      *piVar1 = *piVar1 + -1;
      UNLOCK();
    }
    piVar1 = *(int **)(param_1 + 0x8c);
    if (piVar1 != (int *)0x0) {
      LOCK();
      *piVar1 = *piVar1 + -1;
      UNLOCK();
    }
    puVar2 = (undefined4 *)(param_1 + 0x28);
    iVar3 = 6;
    do {
      if (((undefined *)puVar2[-2] != &DAT_100231f8) &&
         (piVar1 = (int *)*puVar2, piVar1 != (int *)0x0)) {
        LOCK();
        *piVar1 = *piVar1 + -1;
        UNLOCK();
      }
      if ((puVar2[-3] != 0) && (piVar1 = (int *)puVar2[-1], piVar1 != (int *)0x0)) {
        LOCK();
        *piVar1 = *piVar1 + -1;
        UNLOCK();
      }
      puVar2 = puVar2 + 4;
      iVar3 = iVar3 + -1;
    } while (iVar3 != 0);
    FUN_10012cc8(*(undefined ***)(param_1 + 0x9c));
  }
  return;
}



void FUN_10012d72(void)

{
  undefined4 *puVar1;
  undefined **ppuVar2;
  int unaff_EBP;
  
  FUN_1000b8e0(&DAT_10021f88,0xc);
  *(undefined4 *)(unaff_EBP + -0x1c) = 0;
  puVar1 = FUN_1000ff89();
  if (((puVar1[0xd4] & DAT_1002371c) == 0) || (puVar1[0x13] == 0)) {
    FUN_10010f4a(4);
    *(undefined4 *)(unaff_EBP + -4) = 0;
    ppuVar2 = FUN_10012de9(puVar1 + 0x13,DAT_10023d94);
    *(undefined ***)(unaff_EBP + -0x1c) = ppuVar2;
    *(undefined4 *)(unaff_EBP + -4) = 0xfffffffe;
    FUN_10012dd8();
    if (ppuVar2 == (undefined **)0x0) {
      FUN_1000ee45();
      FUN_10010f92(4);
      return;
    }
  }
  FUN_1000b926();
  return;
}



void FUN_10012dd8(void)

{
  FUN_10010f92(4);
  return;
}



undefined ** __cdecl FUN_10012de9(int *param_1,undefined **param_2)

{
  undefined **ppuVar1;
  
  if ((param_2 == (undefined **)0x0) || (param_1 == (int *)0x0)) {
    param_2 = (undefined **)0x0;
  }
  else {
    ppuVar1 = (undefined **)*param_1;
    if (ppuVar1 != param_2) {
      *param_1 = (int)param_2;
      FUN_10012aa8((int)param_2);
      if (((ppuVar1 != (undefined **)0x0) &&
          (FUN_10012cf1((int)ppuVar1), ppuVar1[3] == (undefined *)0x0)) &&
         (ppuVar1 != &PTR_DAT_10023138)) {
        FUN_10012b25((int)ppuVar1);
      }
    }
  }
  return param_2;
}



undefined4 __cdecl FUN_10012e39(uint *param_1,uint param_2,int param_3,int param_4)

{
  uint uVar1;
  undefined4 *puVar2;
  int iVar3;
  char *pcVar4;
  uint *puVar5;
  char cVar6;
  char *pcVar7;
  undefined4 uVar8;
  
  if ((param_1 != (uint *)0x0) && (param_2 != 0)) {
    *(undefined1 *)param_1 = 0;
    iVar3 = param_3;
    if (param_3 < 1) {
      iVar3 = 0;
    }
    if (param_2 <= iVar3 + 1U) {
      puVar2 = FUN_1000f661();
      uVar8 = 0x22;
      goto LAB_10012e4d;
    }
    if (param_4 != 0) {
      pcVar4 = (char *)((int)param_1 + 1);
      pcVar7 = *(char **)(param_4 + 8);
      *(undefined1 *)param_1 = 0x30;
      for (; 0 < param_3; param_3 = param_3 + -1) {
        cVar6 = *pcVar7;
        if (cVar6 == '\0') {
          cVar6 = '0';
        }
        else {
          pcVar7 = pcVar7 + 1;
        }
        *pcVar4 = cVar6;
        pcVar4 = pcVar4 + 1;
      }
      *pcVar4 = '\0';
      if ((-1 < param_3) && ('4' < *pcVar7)) {
        while (pcVar4 = pcVar4 + -1, *pcVar4 == '9') {
          *pcVar4 = '0';
        }
        *pcVar4 = *pcVar4 + '\x01';
      }
      if ((char)*param_1 == '1') {
        *(int *)(param_4 + 4) = *(int *)(param_4 + 4) + 1;
      }
      else {
        puVar5 = (uint *)((int)param_1 + 1);
        do {
          uVar1 = *puVar5;
          puVar5 = (uint *)((int)puVar5 + 1);
        } while ((char)uVar1 != '\0');
        FUN_10019170(param_1,(uint *)((int)param_1 + 1),
                     (uint)((int)puVar5 + (1 - ((int)param_1 + 2))));
      }
      return 0;
    }
  }
  puVar2 = FUN_1000f661();
  uVar8 = 0x16;
LAB_10012e4d:
  *puVar2 = uVar8;
  FUN_1000f38f();
  return uVar8;
}



uint * __fastcall FUN_10012ef5(uint *param_1)

{
  FUN_100158bb(param_1);
  if (((byte)*param_1 & 0x1f) == 0x1f) {
    *(undefined1 *)(param_1 + 2) = 0;
  }
  else {
    FUN_10015921(param_1);
    *(undefined1 *)(param_1 + 2) = 1;
  }
  return param_1;
}



// WARNING: Removing unreachable block (ram,0x10013287)
// WARNING: Removing unreachable block (ram,0x10013262)

ulonglong __cdecl FUN_10012f20(uint *param_1,uint *param_2)

{
  ulonglong uVar1;
  uint uVar2;
  uint extraout_ECX;
  uint uVar3;
  uint extraout_ECX_00;
  uint uVar4;
  uint *puVar5;
  uint uVar6;
  int iVar7;
  uint *puVar8;
  uint uVar9;
  undefined4 uVar10;
  bool bVar11;
  undefined8 uVar12;
  longlong lVar13;
  ulonglong uVar14;
  uint local_21c [115];
  uint *local_50;
  undefined4 local_4c;
  undefined8 local_48;
  int local_40;
  uint local_3c;
  uint local_38;
  uint local_34;
  uint local_2c;
  int local_28;
  uint local_24;
  uint local_20;
  int local_1c;
  uint local_18;
  uint *local_14;
  uint local_10;
  uint local_c;
  uint local_8;
  
  uVar3 = *param_1;
  if (uVar3 == 0) {
    return 0;
  }
  local_3c = *param_2;
  if (local_3c == 0) {
    return 0;
  }
  local_10 = uVar3 - 1;
  uVar6 = local_3c - 1;
  if (uVar6 == 0) {
    local_2c = param_2[1];
    if (local_2c == 1) {
      uVar3 = param_1[1];
      *param_1 = 0;
      FUN_1001476a(param_1 + 1,(undefined1 *)0x1cc,local_21c,(undefined1 *)0x0);
      return (ulonglong)uVar3;
    }
    if (local_10 == 0) {
      uVar3 = param_1[1];
      *param_1 = 0;
      FUN_1001476a(param_1 + 1,(undefined1 *)0x1cc,local_21c,(undefined1 *)0x0);
      uVar6 = uVar3 % local_2c;
      param_1[1] = uVar6;
      *param_1 = (uint)(uVar6 != 0);
      return (ulonglong)uVar3 / (ulonglong)local_2c;
    }
    uVar6 = 0;
    local_c = 0;
    local_8 = 0;
    local_14 = (uint *)0x0;
    if (local_10 != 0xffffffff) {
      puVar5 = param_1 + uVar3;
      local_20 = uVar3;
      do {
        uVar12 = FUN_10018870(*puVar5,uVar6,local_2c,0);
        local_48 = CONCAT44((int)((ulonglong)uVar12 >> 0x20),(undefined4)local_48);
        puVar5 = puVar5 + -1;
        local_14 = param_1;
        local_8 = local_c;
        local_20 = local_20 - 1;
        uVar6 = extraout_ECX;
        local_c = (int)uVar12;
      } while (local_20 != 0);
      local_20 = 0;
    }
    *param_1 = 0;
    FUN_1001476a(param_1 + 1,(undefined1 *)0x1cc,local_21c,(undefined1 *)0x0);
    param_1[1] = uVar6;
    param_1[2] = (uint)local_14;
    *param_1 = (local_14 != (uint *)0x0) + 1;
    return CONCAT44(local_8,local_c);
  }
  if (uVar6 <= local_10) {
    iVar7 = local_10 - uVar6;
    if (iVar7 <= (int)local_10) {
      puVar5 = param_1 + uVar3;
      puVar8 = param_2 + (local_10 - iVar7) + 1;
      uVar3 = local_10;
      do {
        if (*puVar8 != *puVar5) {
          if (param_1[uVar3 + 1] <= param_2[(uVar3 - iVar7) + 1]) goto LAB_100130d6;
          break;
        }
        uVar3 = uVar3 - 1;
        puVar8 = puVar8 + -1;
        puVar5 = puVar5 + -1;
      } while (iVar7 <= (int)uVar3);
    }
    iVar7 = iVar7 + 1;
LAB_100130d6:
    if (iVar7 != 0) {
      local_38 = param_2[local_3c];
      local_24 = param_2[local_3c - 1];
      local_28 = 0x1f;
      if (local_38 != 0) {
        for (; local_38 >> local_28 == 0; local_28 = local_28 + -1) {
        }
      }
      if (local_38 == 0) {
        local_28 = 0x20;
      }
      else {
        local_28 = 0x1f - local_28;
      }
      local_40 = 0x20 - local_28;
      if (local_28 != 0) {
        uVar3 = local_24 >> ((byte)local_40 & 0x1f);
        local_24 = local_24 << ((byte)local_28 & 0x1f);
        local_38 = local_38 << ((byte)local_28 & 0x1f) | uVar3;
        if (2 < local_3c) {
          local_24 = local_24 | param_2[local_3c - 2] >> ((byte)local_40 & 0x1f);
        }
      }
      local_4c = 0;
      local_20 = iVar7 + -1;
      if ((int)local_20 < 0) {
        uVar10 = 0;
        local_4c = 0;
      }
      else {
        local_14 = param_1 + iVar7;
        local_c = local_20 + local_3c;
        local_50 = param_1 + (local_c - 1);
        uVar10 = local_4c;
        do {
          local_4c = uVar10;
          if (local_10 < local_c) {
            local_34 = 0;
          }
          else {
            local_34 = local_50[2];
          }
          uVar3 = local_50[1];
          local_18 = *local_50;
          local_2c = 0;
          local_8 = local_34;
          if (local_28 != 0) {
            uVar3 = local_18 >> ((byte)local_40 & 0x1f);
            lVar13 = FUN_10018ae0((byte)local_28,local_34);
            local_8 = (uint)((ulonglong)lVar13 >> 0x20);
            uVar3 = uVar3 | (uint)lVar13;
            local_18 = local_18 << ((byte)local_28 & 0x1f);
            if (2 < local_c) {
              local_18 = local_18 | param_1[local_3c + local_20 + -2] >> ((byte)local_40 & 0x1f);
            }
          }
          local_48 = FUN_10018870(uVar3,local_8,local_38,0);
          local_1c = (int)(local_48 >> 0x20);
          local_8 = (uint)local_48;
          local_2c = 0;
          uVar14 = (ulonglong)extraout_ECX_00;
          if (local_1c != 0) {
            lVar13 = FUN_10018970((uint)(local_48 - 0xffffffff),(int)(local_48 - 0xffffffff >> 0x20)
                                  ,local_38,0);
            uVar14 = lVar13 + uVar14;
            local_2c = (uint)(uVar14 >> 0x20);
            local_48 = 0xffffffff;
          }
          local_1c = (int)(local_48 >> 0x20);
          uVar3 = (uint)uVar14;
          uVar1 = local_48;
          if ((int)(uVar14 >> 0x20) == 0) {
            while( true ) {
              uVar6 = (uint)local_48;
              local_8 = local_18;
              uVar14 = FUN_10018970(local_24,0,uVar6,(int)(local_48 >> 0x20));
              if (uVar14 <= CONCAT44(uVar3,local_8)) break;
              bVar11 = uVar6 != 0;
              uVar6 = uVar6 - 1;
              local_1c = local_1c + -1 + (uint)bVar11;
              bVar11 = CARRY4(uVar3,local_38);
              uVar3 = uVar3 + local_38;
              local_48 = CONCAT44(local_1c,uVar6);
              if (local_2c + bVar11 != 0) break;
              local_2c = 0;
            }
            uVar1 = CONCAT44(local_1c,uVar6);
          }
          if (uVar1 != 0) {
            uVar6 = 0;
            uVar3 = 0;
            if (local_3c != 0) {
              local_10 = local_3c;
              puVar8 = local_14;
              puVar5 = param_2;
              do {
                puVar5 = puVar5 + 1;
                lVar13 = (local_48 & 0xffffffff) * (ulonglong)*puVar5;
                uVar2 = (uint)lVar13;
                uVar9 = uVar6 + uVar2;
                uVar6 = uVar3 + (int)((ulonglong)lVar13 >> 0x20) + local_48._4_4_ * *puVar5 +
                        (uint)CARRY4(uVar6,uVar2);
                uVar3 = 0;
                if (*puVar8 < uVar9) {
                  bVar11 = 0xfffffffe < uVar6;
                  uVar6 = uVar6 + 1;
                  uVar3 = (uint)bVar11;
                }
                *puVar8 = *puVar8 - uVar9;
                puVar8 = puVar8 + 1;
                local_10 = local_10 - 1;
              } while (local_10 != 0);
            }
            if ((uVar3 != 0) || (local_34 < uVar6)) {
              if (local_3c != 0) {
                uVar6 = 0;
                puVar8 = local_14;
                uVar3 = local_3c;
                puVar5 = param_2;
                do {
                  puVar5 = puVar5 + 1;
                  uVar2 = *puVar8;
                  uVar9 = *puVar5;
                  uVar4 = uVar2 + *puVar5;
                  *puVar8 = uVar4 + uVar6;
                  uVar6 = (uint)CARRY4(uVar2,uVar9) + (uint)CARRY4(uVar4,uVar6);
                  uVar3 = uVar3 - 1;
                  puVar8 = puVar8 + 1;
                } while (uVar3 != 0);
              }
              uVar1 = uVar1 - 1;
            }
            local_10 = local_c - 1;
          }
          local_1c = (int)(uVar1 >> 0x20);
          uVar10 = (undefined4)uVar1;
          local_14 = local_14 + -1;
          local_20 = local_20 + -1;
          local_50 = local_50 + -1;
          local_c = local_c - 1;
        } while (-1 < (int)local_20);
      }
      uVar3 = local_10 + 1;
      if (uVar3 < *param_1) {
        puVar5 = param_1 + local_10 + 2;
        uVar6 = uVar3;
        do {
          *puVar5 = 0;
          puVar5 = puVar5 + 1;
          uVar6 = uVar6 + 1;
        } while (uVar6 < *param_1);
      }
      *param_1 = uVar3;
      while ((uVar3 != 0 && (param_1[*param_1] == 0))) {
        uVar3 = *param_1 - 1;
        *param_1 = uVar3;
      }
      return CONCAT44(local_4c,uVar10);
    }
  }
  return 0;
}



void __cdecl
FUN_100133ce(int param_1,uint param_2,int param_3,int *param_4,char *param_5,int param_6)

{
  byte bVar1;
  ulonglong uVar2;
  bool bVar3;
  int *piVar4;
  char cVar5;
  int iVar6;
  undefined1 *puVar7;
  uint uVar8;
  int iVar9;
  uint uVar10;
  undefined4 extraout_EDX;
  uint *puVar11;
  uint *puVar12;
  uint *puVar13;
  uint *puVar14;
  char *pcVar15;
  uint *puVar16;
  uint uVar17;
  float10 fVar18;
  ulonglong uVar19;
  longlong lVar20;
  char *pcVar22;
  double dVar21;
  uint local_964 [115];
  uint local_798 [2];
  char local_790;
  int local_788;
  int *local_784;
  char *local_780;
  char *local_77c;
  uint local_778;
  uint *local_774;
  uint local_770;
  undefined8 local_76c;
  uint *local_764;
  uint *local_760;
  uint *local_75c;
  uint *local_758;
  uint *local_754;
  uint *local_750;
  undefined1 local_749;
  uint *local_748;
  uint local_744 [115];
  uint *local_578;
  uint local_574 [115];
  uint *local_3a8;
  uint local_3a4 [115];
  uint *local_1d8;
  uint local_1d4 [115];
  uint local_8;
  
  pcVar15 = param_5;
  piVar4 = param_4;
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  local_784 = param_4;
  local_780 = param_5;
  FUN_10012ef5(local_798);
  uVar10 = param_2;
  iVar9 = param_1;
  cVar5 = '-';
  if ((param_2 & 0x80000000) == 0) {
    cVar5 = ' ';
  }
  *piVar4 = (int)cVar5;
  piVar4[2] = (int)pcVar15;
  if (((param_2 & 0x7ff00000) == 0) && (param_1 == 0 && (param_2 & 0xfffff) == 0)) {
    pcVar22 = "0";
    local_784[1] = 0;
  }
  else {
    iVar6 = FUN_10010132(&param_1);
    if (iVar6 != 0) {
      local_784[1] = 1;
    }
    if (iVar6 == 1) {
      pcVar22 = "1#INF";
    }
    else if (iVar6 == 2) {
      pcVar22 = "1#QNAN";
    }
    else if (iVar6 == 3) {
      pcVar22 = "1#SNAN";
    }
    else {
      if (iVar6 != 4) {
        param_2 = uVar10 & 0x7fffffff;
        local_788 = 0;
        local_77c = (char *)(param_3 + 1);
        uVar19 = CONCAT44(uVar10,iVar9) & 0x7fffffffffffffff;
        local_76c._4_4_ = (uint)(uVar19 >> 0x20);
        uVar10 = local_76c._4_4_ >> 0x14;
        if (uVar10 != 0) {
          iVar6 = 0x100000;
        }
        else {
          iVar6 = 0;
        }
        local_76c._0_4_ = (uint)uVar19;
        uVar8 = (uint)local_76c;
        uVar17 = (local_76c._4_4_ & 0xfffff) + iVar6;
        puVar12 = (uint *)(uVar10 + ((uVar10 == 0) - 0x433));
        param_1 = iVar9;
        local_76c = uVar19;
        local_750 = puVar12;
        fVar18 = (float10)FUN_100159b0();
        dVar21 = (double)fVar18;
        FUN_10015ac0(dVar21);
        uVar19 = FUN_10018b00((int)((ulonglong)dVar21 >> 0x20),extraout_EDX);
        local_770 = (uint)uVar19;
        if ((local_770 == 0x7fffffff) || (local_770 == 0x80000000)) {
          local_770 = 0;
        }
        local_1d4[0] = uVar8;
        local_1d4[1] = uVar17;
        uVar10 = (uint)(uVar17 != 0);
        puVar11 = (uint *)(uVar10 + 1);
        local_1d8 = puVar11;
        if ((int)puVar12 < 0) {
          if (puVar12 == (uint *)0xfffffc02) {
LAB_10013a70:
            uVar10 = local_1d4[uVar10];
            local_76c = local_76c & 0xffffffff;
            iVar9 = 0x1f;
            if (uVar10 != 0) {
              for (; uVar10 >> iVar9 == 0; iVar9 = iVar9 + -1) {
              }
            }
            if (uVar10 == 0) {
              iVar9 = 0;
            }
            else {
              iVar9 = iVar9 + 1;
            }
            local_749 = iVar9 == 0x20;
            if ((puVar11 == (uint *)0x73) && ((bool)local_749)) {
              bVar3 = true;
            }
            else {
              bVar3 = false;
            }
            if (((uint *)0x73 < puVar11) || (bVar3)) {
              local_578 = (uint *)0x0;
              local_1d8 = (uint *)0x0;
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_574,(undefined1 *)0x0);
            }
            else {
              puVar13 = (uint *)0x72;
              if (puVar11 < (uint *)0x72) {
                puVar13 = puVar11;
              }
              if (puVar13 != (uint *)0xffffffff) {
                puVar16 = local_1d4 + (int)puVar13;
                puVar14 = puVar13;
                local_758 = puVar16;
                do {
                  if (puVar14 < puVar11) {
                    local_754 = (uint *)*puVar16;
                  }
                  else {
                    local_754 = (uint *)0x0;
                  }
                  if ((uint *)((int)puVar14 + -1) < puVar11) {
                    uVar10 = puVar16[-1];
                  }
                  else {
                    uVar10 = 0;
                  }
                  puVar16 = puVar16 + -1;
                  puVar14 = (uint *)((int)puVar14 + -1);
                  *local_758 = uVar10 >> 0x1f ^ (int)local_754 * 2;
                  local_758 = local_758 + -1;
                  puVar11 = local_1d8;
                  puVar12 = local_750;
                } while (puVar14 != (uint *)0xffffffff);
              }
              local_1d8 = puVar13;
              if ((bool)local_749) {
                local_1d8 = (uint *)((int)puVar13 + 1);
              }
            }
            uVar10 = 1U - (int)puVar12 >> 5;
            FUN_1000c000((int *)local_574,0,(undefined1 *)(uVar10 * 4));
            local_574[uVar10] = 1 << ((byte)(1U - (int)puVar12) & 0x1f);
          }
          else {
            local_574[0] = 0;
            puVar13 = (uint *)0x2;
            local_574[1] = 0x100000;
            local_578 = (uint *)0x2;
            if (puVar11 != (uint *)0x2) goto LAB_10013a70;
            iVar9 = 0;
            do {
              if (*(int *)((int)local_574 + iVar9) != *(int *)((int)local_1d4 + iVar9))
              goto LAB_10013a70;
              iVar9 = iVar9 + 4;
            } while (iVar9 != 8);
            local_76c = local_76c & 0xffffffff;
            iVar9 = 0x1f;
            if (uVar17 != 0) {
              for (; uVar17 >> iVar9 == 0; iVar9 = iVar9 + -1) {
              }
            }
            if (uVar17 == 0) {
              iVar9 = 0;
            }
            else {
              iVar9 = iVar9 + 1;
            }
            local_749 = 0x20U - iVar9 < 2;
            puVar12 = local_1d4 + 2;
            local_758 = puVar12;
            do {
              if (puVar13 < puVar11) {
                local_754 = (uint *)*puVar12;
              }
              else {
                local_754 = (uint *)0x0;
              }
              if ((uint *)((int)puVar13 + -1) < puVar11) {
                uVar10 = puVar12[-1];
              }
              else {
                uVar10 = 0;
              }
              puVar12 = puVar12 + -1;
              puVar13 = (uint *)((int)puVar13 + -1);
              *local_758 = uVar10 >> 0x1e ^ (int)local_754 << 2;
              local_758 = local_758 + -1;
              puVar11 = local_1d8;
            } while (puVar13 != (uint *)0xffffffff);
            local_1d8 = (uint *)((byte)local_749 + 2);
            local_75c = (uint *)(2 - (int)local_750);
            uVar10 = (uint)local_75c >> 5;
            FUN_1000c000((int *)local_574,0,(undefined1 *)(uVar10 * 4));
            local_574[uVar10] = 1 << ((byte)local_75c & 0x1f);
          }
          local_578 = (uint *)(uVar10 + 1);
          local_3a8 = local_578;
          FUN_1001476a(local_3a4,(undefined1 *)0x1cc,local_574,(undefined1 *)((int)local_578 * 4));
        }
        else {
          local_574[0] = 0;
          local_574[1] = 0x100000;
          local_578 = (uint *)0x2;
          if (puVar11 == (uint *)0x2) {
            iVar9 = 0;
            do {
              if (*(int *)((int)local_574 + iVar9) != *(int *)((int)local_1d4 + iVar9))
              goto LAB_10013780;
              iVar9 = iVar9 + 4;
            } while (iVar9 != 8);
            local_760 = (uint *)((int)local_750 + 2U & 0x1f);
            local_774 = (uint *)(0x20 - (int)local_760);
            puVar12 = (uint *)((int)local_750 + 2U >> 5);
            local_754 = puVar12;
            lVar20 = FUN_10018ae0((byte)local_774,0);
            local_76c = local_76c & 0xffffffff;
            local_75c = (uint *)((int)lVar20 + -1);
            iVar9 = 0x1f;
            if (uVar17 != 0) {
              for (; uVar17 >> iVar9 == 0; iVar9 = iVar9 + -1) {
              }
            }
            local_778 = ~(uint)local_75c;
            if (uVar17 == 0) {
              iVar9 = 0;
            }
            else {
              iVar9 = iVar9 + 1;
            }
            local_758 = (uint *)((int)puVar12 + 2);
            local_749 = (uint *)(0x20 - iVar9) < local_760;
            if ((local_758 == (uint *)0x73) && ((bool)local_749)) {
              bVar3 = true;
            }
            else {
              bVar3 = false;
            }
            if ((0x73 < local_758) || (bVar3)) {
              local_578 = (uint *)0x0;
              local_1d8 = (uint *)0x0;
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_574,(undefined1 *)0x0);
            }
            else {
              if (0x71 < local_758) {
                local_758 = (uint *)0x72;
              }
              local_764 = local_758;
              if (local_758 != (uint *)0xffffffff) {
                puVar13 = (uint *)((int)local_758 - (int)local_754);
                local_750 = local_1d4 + (int)puVar13;
                do {
                  puVar12 = local_754;
                  if (local_764 < local_754) break;
                  if (puVar13 < puVar11) {
                    uVar10 = *local_750;
                  }
                  else {
                    uVar10 = 0;
                  }
                  if ((uint *)((int)puVar13 + -1) < puVar11) {
                    uVar17 = local_750[-1];
                  }
                  else {
                    uVar17 = 0;
                  }
                  local_1d4[(int)local_764] =
                       (uVar17 & local_778) >> ((byte)local_774 & 0x1f) |
                       (uVar10 & (uint)local_75c) << ((byte)local_760 & 0x1f);
                  local_764 = (uint *)((int)local_764 + -1);
                  puVar13 = (uint *)((int)puVar13 + -1);
                  local_750 = local_750 + -1;
                  puVar11 = local_1d8;
                } while (local_764 != (uint *)0xffffffff);
              }
              if (puVar12 != (uint *)0x0) {
                puVar11 = local_1d4;
                for (; puVar12 != (uint *)0x0; puVar12 = (uint *)((int)puVar12 + -1)) {
                  *puVar11 = 0;
                  puVar11 = puVar11 + 1;
                }
              }
              local_1d8 = local_758;
              if ((bool)local_749) {
                local_1d8 = (uint *)((int)local_758 + 1);
              }
            }
            local_574[0] = 4;
          }
          else {
LAB_10013780:
            local_754 = (uint *)((int)local_750 + 1U & 0x1f);
            local_774 = (uint *)(0x20 - (int)local_754);
            puVar12 = (uint *)((int)local_750 + 1U >> 5);
            local_750 = puVar12;
            lVar20 = FUN_10018ae0((byte)local_774,0);
            uVar10 = local_1d4[uVar10];
            local_75c = (uint *)((int)lVar20 + -1);
            local_76c = local_76c & 0xffffffff;
            iVar9 = 0x1f;
            if (uVar10 != 0) {
              for (; uVar10 >> iVar9 == 0; iVar9 = iVar9 + -1) {
              }
            }
            local_778 = ~(uint)local_75c;
            if (uVar10 == 0) {
              iVar9 = 0;
            }
            else {
              iVar9 = iVar9 + 1;
            }
            local_764 = (uint *)((int)puVar11 + (int)puVar12);
            local_749 = (uint *)(0x20 - iVar9) < local_754;
            if ((local_764 == (uint *)0x73) && ((bool)local_749)) {
              bVar3 = true;
            }
            else {
              bVar3 = false;
            }
            if (((uint *)0x73 < local_764) || (bVar3)) {
              local_578 = (uint *)0x0;
              local_1d8 = (uint *)0x0;
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_574,(undefined1 *)0x0);
            }
            else {
              if ((uint *)0x71 < local_764) {
                local_764 = (uint *)0x72;
              }
              local_758 = local_764;
              if (local_764 != (uint *)0xffffffff) {
                puVar13 = (uint *)((int)local_764 - (int)local_750);
                local_760 = local_1d4 + (int)puVar13;
                do {
                  puVar12 = local_750;
                  if (local_758 < local_750) break;
                  if (puVar13 < puVar11) {
                    uVar10 = *local_760;
                  }
                  else {
                    uVar10 = 0;
                  }
                  if ((uint *)((int)puVar13 + -1) < puVar11) {
                    uVar17 = local_760[-1];
                  }
                  else {
                    uVar17 = 0;
                  }
                  local_760 = local_760 + -1;
                  local_1d4[(int)local_758] =
                       (uVar10 & (uint)local_75c) << ((byte)local_754 & 0x1f) |
                       (uVar17 & local_778) >> ((byte)local_774 & 0x1f);
                  local_758 = (uint *)((int)local_758 + -1);
                  puVar13 = (uint *)((int)puVar13 + -1);
                  puVar11 = local_1d8;
                } while (local_758 != (uint *)0xffffffff);
              }
              if (puVar12 != (uint *)0x0) {
                puVar11 = local_1d4;
                for (; puVar12 != (uint *)0x0; puVar12 = (uint *)((int)puVar12 + -1)) {
                  *puVar11 = 0;
                  puVar11 = puVar11 + 1;
                }
              }
              local_1d8 = local_764;
              if ((bool)local_749) {
                local_1d8 = (uint *)((int)local_764 + 1);
              }
            }
            local_574[0] = 2;
          }
          local_3a8 = (uint *)0x1;
          local_574[1] = 0;
          local_578 = (uint *)0x1;
          FUN_1001476a(local_3a4,(undefined1 *)0x1cc,local_574,(undefined1 *)0x4);
        }
        local_778 = 10;
        if ((int)local_770 < 0) {
          local_75c = (uint *)(-local_770 % 10);
          for (local_758 = (uint *)(-local_770 / 10); local_758 != (uint *)0x0;
              local_758 = (uint *)((int)local_758 - (int)local_750)) {
            local_750 = local_758;
            if ((uint *)0x26 < local_758) {
              local_750 = (uint *)0x26;
            }
            uVar10 = (uint)(byte)(&DAT_1001d776)[(int)local_750 * 4];
            bVar1 = (&DAT_1001d777)[(int)local_750 * 4];
            local_578 = (uint *)(uVar10 + bVar1);
            FUN_1000c000((int *)local_574,0,(undefined1 *)(uVar10 * 4));
            FUN_10018bf0(local_574 + uVar10,
                         (uint *)(&UNK_1001ce70 +
                                 (uint)*(ushort *)(&UNK_1001d774 + (int)local_750 * 4) * 4),
                         (uint)bVar1 << 2);
            uVar10 = local_1d4[0];
            local_764 = local_578;
            if (local_578 < (uint *)0x2) {
              if (local_574[0] == 0) {
LAB_100140f9:
                local_1d8 = (uint *)0x0;
                puVar7 = (undefined1 *)0x0;
                puVar12 = local_964;
                goto LAB_10014385;
              }
              if ((local_574[0] == 1) || (local_1d8 == (uint *)0x0)) goto LAB_10014396;
              uVar17 = 0;
              local_76c = CONCAT44(local_1d8,(uint)local_76c);
              puVar12 = (uint *)0x0;
              do {
                lVar20 = (ulonglong)local_574[0] * (ulonglong)local_1d4[(int)puVar12] +
                         (ulonglong)uVar17;
                local_1d4[(int)puVar12] = (uint)lVar20;
                uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                puVar12 = (uint *)((int)puVar12 + 1);
              } while (puVar12 != local_1d8);
LAB_10014159:
              if (uVar17 == 0) goto LAB_10014396;
              if (local_1d8 < (uint *)0x73) {
                local_1d4[(int)local_1d8] = uVar17;
                local_1d8 = (uint *)((int)local_1d8 + 1);
                goto LAB_10014396;
              }
LAB_10014434:
              local_1d8 = (uint *)0x0;
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_964,(undefined1 *)0x0);
              bVar3 = false;
            }
            else {
              if (local_1d8 < (uint *)0x2) {
                local_1d8 = local_578;
                FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_574,
                             (undefined1 *)((int)local_578 << 2));
                if (uVar10 != 0) {
                  if ((uVar10 != 1) && (local_1d8 != (uint *)0x0)) {
                    uVar17 = 0;
                    local_76c = CONCAT44(local_1d8,(uint)local_76c);
                    puVar12 = (uint *)0x0;
                    do {
                      lVar20 = (ulonglong)uVar10 * (ulonglong)local_1d4[(int)puVar12] +
                               (ulonglong)uVar17;
                      local_1d4[(int)puVar12] = (uint)lVar20;
                      uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                      puVar12 = (uint *)((int)puVar12 + 1);
                    } while (puVar12 != local_1d8);
                    goto LAB_10014159;
                  }
                  goto LAB_10014396;
                }
                goto LAB_100140f9;
              }
              puVar12 = local_574;
              if (local_578 < local_1d8) {
                local_774 = local_1d4;
                local_764 = local_1d8;
                local_754 = local_578;
              }
              else {
                puVar12 = local_1d4;
                local_774 = local_574;
                local_754 = local_1d8;
              }
              local_1d8 = (uint *)0x0;
              puVar11 = (uint *)0x0;
              local_748 = (uint *)0x0;
              if (local_754 != (uint *)0x0) {
                local_788 = (int)puVar12 - (int)local_744;
                do {
                  uVar10 = *(uint *)((int)local_744 + local_788 + (int)puVar11 * 4);
                  local_76c = CONCAT44(uVar10,(uint)local_76c);
                  if (uVar10 == 0) {
                    if (puVar11 == local_1d8) {
                      local_744[(int)puVar11] = 0;
                      local_1d8 = (uint *)((int)puVar11 + 1);
                      local_748 = local_1d8;
                    }
                  }
                  else {
                    uVar17 = 0;
                    local_760 = (uint *)0x0;
                    puVar12 = puVar11;
                    if (local_764 != (uint *)0x0) {
                      do {
                        if (puVar12 == (uint *)0x73) break;
                        if (puVar12 == local_1d8) {
                          local_744[(int)puVar12] = 0;
                          local_748 = (uint *)((int)local_760 + 1U + (int)puVar11);
                        }
                        lVar20 = (ulonglong)local_774[(int)local_760] * (ulonglong)uVar10 +
                                 (ulonglong)uVar17;
                        uVar8 = (uint)lVar20;
                        puVar13 = local_744 + (int)puVar12;
                        uVar17 = *puVar13;
                        *puVar13 = *puVar13 + uVar8;
                        uVar17 = (int)((ulonglong)lVar20 >> 0x20) + (uint)CARRY4(uVar17,uVar8);
                        local_760 = (uint *)((int)local_760 + 1);
                        puVar12 = (uint *)((int)puVar12 + 1);
                        local_1d8 = local_748;
                      } while (local_760 != local_764);
                      do {
                        if (uVar17 == 0) break;
                        if (puVar12 == (uint *)0x73) goto LAB_10014434;
                        if (puVar12 == local_1d8) {
                          local_744[(int)puVar12] = 0;
                          local_748 = (uint *)((int)puVar12 + 1);
                        }
                        puVar13 = local_744 + (int)puVar12;
                        uVar10 = *puVar13;
                        *puVar13 = *puVar13 + uVar17;
                        uVar17 = (uint)CARRY4(uVar10,uVar17);
                        puVar12 = (uint *)((int)puVar12 + 1);
                        local_1d8 = local_748;
                      } while( true );
                    }
                    if (puVar12 == (uint *)0x73) goto LAB_10014434;
                  }
                  puVar11 = (uint *)((int)puVar11 + 1);
                } while (puVar11 != local_754);
              }
              puVar7 = (undefined1 *)((int)local_1d8 << 2);
              puVar12 = local_744;
LAB_10014385:
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,puVar12,puVar7);
LAB_10014396:
              bVar3 = true;
            }
            if (!bVar3) goto LAB_10014482;
          }
          if (local_75c != (uint *)0x0) {
            uVar10 = *(uint *)(&DAT_1001d80c + (int)local_75c * 2);
            local_76c = CONCAT44(uVar10,(uint)local_76c);
            if (uVar10 == 0) {
LAB_10014482:
              local_1d8 = (uint *)0x0;
              puVar12 = local_1d4;
              goto LAB_1001448f;
            }
            if ((uVar10 != 1) && (local_1d8 != (uint *)0x0)) {
              uVar17 = 0;
              puVar12 = (uint *)0x0;
              do {
                lVar20 = (ulonglong)uVar10 * (ulonglong)local_1d4[(int)puVar12] + (ulonglong)uVar17;
                local_1d4[(int)puVar12] = (uint)lVar20;
                uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                puVar12 = (uint *)((int)puVar12 + 1);
              } while (puVar12 != local_1d8);
              if (uVar17 != 0) {
                if ((uint *)0x72 < local_1d8) goto LAB_10014482;
                local_1d4[(int)local_1d8] = uVar17;
                local_1d8 = (uint *)((int)local_1d8 + 1);
              }
            }
          }
        }
        else {
          local_774 = (uint *)(local_770 / 10);
          local_76c = CONCAT44(local_770 % 10,(uint)local_76c);
          uVar10 = local_770 % 10;
          if (local_774 != (uint *)0x0) {
            do {
              local_760 = local_774;
              if ((uint *)0x26 < local_774) {
                local_760 = (uint *)0x26;
              }
              uVar10 = (uint)(byte)(&DAT_1001d776)[(int)local_760 * 4];
              bVar1 = (&DAT_1001d777)[(int)local_760 * 4];
              local_578 = (uint *)(uVar10 + bVar1);
              FUN_1000c000((int *)local_574,0,(undefined1 *)(uVar10 * 4));
              FUN_10018bf0(local_574 + uVar10,
                           (uint *)(&UNK_1001ce70 +
                                   (uint)*(ushort *)(&UNK_1001d774 + (int)local_760 * 4) * 4),
                           (uint)bVar1 << 2);
              uVar10 = local_3a4[0];
              local_764 = local_578;
              if (local_578 < (uint *)0x2) {
                if (local_574[0] == 0) {
                  puVar7 = (undefined1 *)0x0;
                  local_748 = (uint *)0x0;
                  local_3a8 = (uint *)0x0;
LAB_10013f42:
                  puVar12 = local_744;
                  goto LAB_10013f49;
                }
                if ((local_574[0] == 1) || (local_3a8 == (uint *)0x0)) goto LAB_10013f5a;
                uVar17 = 0;
                puVar12 = (uint *)0x0;
                do {
                  lVar20 = (ulonglong)local_574[0] * (ulonglong)local_3a4[(int)puVar12] +
                           (ulonglong)uVar17;
                  local_3a4[(int)puVar12] = (uint)lVar20;
                  uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                  puVar12 = (uint *)((int)puVar12 + 1);
                } while (puVar12 != local_3a8);
LAB_10013d9a:
                local_75c = local_3a8;
                if (uVar17 == 0) goto LAB_10013f5a;
                if (local_3a8 < (uint *)0x73) {
                  local_3a4[(int)local_3a8] = uVar17;
                  local_3a8 = (uint *)((int)local_3a8 + 1);
                  goto LAB_10013f5a;
                }
                local_578 = (uint *)0x0;
                puVar12 = local_574;
LAB_10013fb7:
                local_3a8 = (uint *)0x0;
                FUN_1001476a(local_3a4,(undefined1 *)0x1cc,puVar12,(undefined1 *)0x0);
                bVar3 = false;
              }
              else {
                if ((uint *)0x1 < local_3a8) {
                  puVar12 = local_574;
                  if (local_578 < local_3a8) {
                    local_754 = local_3a4;
                    local_764 = local_3a8;
                    local_758 = local_578;
                  }
                  else {
                    puVar12 = local_3a4;
                    local_754 = local_574;
                    local_758 = local_3a8;
                  }
                  local_3a8 = (uint *)0x0;
                  puVar11 = (uint *)0x0;
                  local_748 = (uint *)0x0;
                  if (local_758 != (uint *)0x0) {
                    local_788 = (int)puVar12 - (int)local_744;
                    do {
                      local_75c = *(uint **)((int)local_744 + local_788 + (int)puVar11 * 4);
                      if (local_75c == (uint *)0x0) {
                        if (puVar11 == local_3a8) {
                          local_744[(int)puVar11] = 0;
                          local_3a8 = (uint *)((int)puVar11 + 1);
                          local_748 = local_3a8;
                        }
                      }
                      else {
                        uVar10 = 0;
                        local_750 = (uint *)0x0;
                        puVar12 = puVar11;
                        if (local_764 != (uint *)0x0) {
                          do {
                            if (puVar12 == (uint *)0x73) break;
                            if (puVar12 == local_3a8) {
                              local_744[(int)puVar12] = 0;
                              local_748 = (uint *)((int)local_750 + 1U + (int)puVar11);
                            }
                            lVar20 = (ulonglong)local_754[(int)local_750] * ZEXT48(local_75c) +
                                     (ulonglong)uVar10;
                            uVar17 = (uint)lVar20;
                            puVar13 = local_744 + (int)puVar12;
                            uVar10 = *puVar13;
                            *puVar13 = *puVar13 + uVar17;
                            uVar10 = (int)((ulonglong)lVar20 >> 0x20) + (uint)CARRY4(uVar10,uVar17);
                            local_750 = (uint *)((int)local_750 + 1);
                            puVar12 = (uint *)((int)puVar12 + 1);
                            local_3a8 = local_748;
                          } while (local_750 != local_764);
                          do {
                            if (uVar10 == 0) break;
                            if (puVar12 == (uint *)0x73) goto LAB_10013fa2;
                            if (puVar12 == local_3a8) {
                              local_744[(int)puVar12] = 0;
                              local_748 = (uint *)((int)puVar12 + 1);
                            }
                            puVar13 = local_744 + (int)puVar12;
                            uVar17 = *puVar13;
                            *puVar13 = *puVar13 + uVar10;
                            uVar10 = (uint)CARRY4(uVar17,uVar10);
                            puVar12 = (uint *)((int)puVar12 + 1);
                            local_3a8 = local_748;
                          } while( true );
                        }
                        if (puVar12 == (uint *)0x73) {
LAB_10013fa2:
                          puVar12 = local_964;
                          goto LAB_10013fb7;
                        }
                      }
                      puVar11 = (uint *)((int)puVar11 + 1);
                    } while (puVar11 != local_758);
                  }
                  puVar7 = (undefined1 *)((int)local_3a8 << 2);
                  goto LAB_10013f42;
                }
                local_3a8 = local_578;
                FUN_1001476a(local_3a4,(undefined1 *)0x1cc,local_574,
                             (undefined1 *)((int)local_578 << 2));
                if (uVar10 != 0) {
                  if ((uVar10 != 1) && (local_3a8 != (uint *)0x0)) {
                    uVar17 = 0;
                    puVar12 = (uint *)0x0;
                    do {
                      lVar20 = (ulonglong)uVar10 * (ulonglong)local_3a4[(int)puVar12] +
                               (ulonglong)uVar17;
                      local_3a4[(int)puVar12] = (uint)lVar20;
                      uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                      puVar12 = (uint *)((int)puVar12 + 1);
                    } while (puVar12 != local_3a8);
                    goto LAB_10013d9a;
                  }
                  goto LAB_10013f5a;
                }
                local_578 = (uint *)0x0;
                local_3a8 = (uint *)0x0;
                puVar7 = (undefined1 *)0x0;
                puVar12 = local_574;
LAB_10013f49:
                FUN_1001476a(local_3a4,(undefined1 *)0x1cc,puVar12,puVar7);
LAB_10013f5a:
                bVar3 = true;
              }
              if (!bVar3) goto LAB_10013fdc;
              local_774 = (uint *)((int)local_774 - (int)local_760);
            } while (local_774 != (uint *)0x0);
            uVar10 = local_76c._4_4_;
          }
          if (uVar10 != 0) {
            uVar10 = *(uint *)(&DAT_1001d80c + uVar10 * 2);
            if (uVar10 == 0) {
LAB_10013fdc:
              local_3a8 = (uint *)0x0;
              puVar12 = local_3a4;
LAB_1001448f:
              FUN_1001476a(puVar12,(undefined1 *)0x1cc,local_964,(undefined1 *)0x0);
            }
            else if (uVar10 != 1) {
              local_76c = CONCAT44(local_3a8,(uint)local_76c);
              if (local_3a8 != (uint *)0x0) {
                uVar17 = 0;
                puVar12 = (uint *)0x0;
                do {
                  lVar20 = (ulonglong)uVar10 * (ulonglong)local_3a4[(int)puVar12] +
                           (ulonglong)uVar17;
                  local_3a4[(int)puVar12] = (uint)lVar20;
                  uVar17 = (uint)((ulonglong)lVar20 >> 0x20);
                  puVar12 = (uint *)((int)puVar12 + 1);
                } while (puVar12 != local_3a8);
                if (uVar17 != 0) {
                  if ((uint *)0x72 < local_3a8) goto LAB_10013fdc;
                  local_3a4[(int)local_3a8] = uVar17;
                  local_3a8 = (uint *)((int)local_3a8 + 1);
                }
              }
            }
          }
        }
        pcVar15 = local_780;
        local_750 = (uint *)local_780;
        if (local_1d8 != (uint *)0x0) {
          uVar10 = 0;
          puVar12 = (uint *)0x0;
          do {
            lVar20 = (ulonglong)local_1d4[(int)puVar12] * 10 + (ulonglong)uVar10;
            local_1d4[(int)puVar12] = (uint)lVar20;
            uVar10 = (uint)((ulonglong)lVar20 >> 0x20);
            puVar12 = (uint *)((int)puVar12 + 1);
          } while (puVar12 != local_1d8);
          local_76c = CONCAT44(uVar10,(uint)local_76c);
          if (uVar10 != 0) {
            if (local_1d8 < (uint *)0x73) {
              local_1d4[(int)local_1d8] = uVar10;
              local_1d8 = (uint *)((int)local_1d8 + 1);
            }
            else {
              local_1d8 = (uint *)0x0;
              FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_964,(undefined1 *)0x0);
            }
          }
        }
        uVar19 = FUN_10012f20((uint *)&local_1d8,(uint *)&local_3a8);
        if ((int)uVar19 == 10) {
          local_770 = local_770 + 1;
          local_750 = (uint *)(pcVar15 + 1);
          *pcVar15 = '1';
          if (local_3a8 != (uint *)0x0) {
            uVar10 = 0;
            puVar12 = (uint *)0x0;
            do {
              lVar20 = (ulonglong)local_3a4[(int)puVar12] * 10 + (ulonglong)uVar10;
              local_3a4[(int)puVar12] = (uint)lVar20;
              uVar10 = (uint)((ulonglong)lVar20 >> 0x20);
              puVar12 = (uint *)((int)puVar12 + 1);
            } while (puVar12 != local_3a8);
            if (uVar10 != 0) {
              if (local_3a8 < (uint *)0x73) {
                local_3a4[(int)local_3a8] = uVar10;
                local_3a8 = (uint *)((int)local_3a8 + 1);
              }
              else {
                local_3a8 = (uint *)0x0;
                FUN_1001476a(local_3a4,(undefined1 *)0x1cc,local_964,(undefined1 *)0x0);
              }
            }
          }
LAB_100145f3:
          pcVar15 = pcVar15 + 1;
          uVar10 = local_770;
        }
        else {
          if ((int)uVar19 != 0) {
            local_750 = (uint *)(pcVar15 + 1);
            *pcVar15 = (char)uVar19 + '0';
            goto LAB_100145f3;
          }
          uVar10 = local_770 - 1;
        }
        local_784[1] = uVar10;
        if ((-1 < (int)uVar10) && (local_77c < 0x80000000)) {
          local_77c = (char *)((int)local_77c + uVar10);
        }
        uVar10 = param_6 - 1U;
        if (local_77c <= param_6 - 1U) {
          uVar10 = (uint)local_77c;
        }
        local_77c = local_780 + uVar10;
        if (pcVar15 != local_77c) {
          do {
            puVar12 = local_750;
            if (local_1d8 == (uint *)0x0) break;
            uVar10 = 0;
            puVar11 = (uint *)0x0;
            do {
              lVar20 = (ulonglong)local_1d4[(int)puVar11] * 1000000000 + (ulonglong)uVar10;
              local_1d4[(int)puVar11] = (uint)lVar20;
              uVar10 = (uint)((ulonglong)lVar20 >> 0x20);
              puVar11 = (uint *)((int)puVar11 + 1);
            } while (puVar11 != local_1d8);
            if (uVar10 != 0) {
              if (local_1d8 < (uint *)0x73) {
                local_1d4[(int)local_1d8] = uVar10;
                local_1d8 = (uint *)((int)local_1d8 + 1);
              }
              else {
                local_1d8 = (uint *)0x0;
                FUN_1001476a(local_1d4,(undefined1 *)0x1cc,local_964,(undefined1 *)0x0);
              }
            }
            uVar19 = FUN_10012f20((uint *)&local_1d8,(uint *)&local_3a8);
            uVar17 = 8;
            uVar10 = (int)local_77c - (int)puVar12;
            do {
              uVar2 = uVar19 & 0xffffffff;
              uVar19 = uVar2 / local_778;
              if (uVar17 <= uVar10) {
                *(char *)((int)puVar12 + uVar17) = (char)(uVar2 % (ulonglong)local_778) + '0';
              }
              uVar17 = uVar17 - 1;
            } while (uVar17 != 0xffffffff);
            if (9 < uVar10) {
              uVar10 = 9;
            }
            pcVar15 = (char *)((int)puVar12 + uVar10);
            local_750 = (uint *)pcVar15;
          } while (pcVar15 != local_77c);
        }
        *pcVar15 = '\0';
        goto LAB_10014736;
      }
      pcVar22 = "1#IND";
    }
  }
  iVar9 = FUN_1000edeb(pcVar15,param_6,(int)pcVar22);
  if (iVar9 != 0) {
                    // WARNING: Subroutine does not return
    FUN_1000f39f();
  }
LAB_10014736:
  if (local_790 != '\0') {
    FUN_100158d8(local_798);
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



undefined4 __cdecl FUN_1001476a(uint *param_1,undefined1 *param_2,uint *param_3,undefined1 *param_4)

{
  undefined4 uVar1;
  undefined4 *puVar2;
  
  if (param_4 == (undefined1 *)0x0) {
    uVar1 = 0;
  }
  else if (param_1 == (uint *)0x0) {
    puVar2 = FUN_1000f661();
    uVar1 = 0x16;
    *puVar2 = 0x16;
    FUN_1000f38f();
  }
  else if ((param_3 == (uint *)0x0) || (param_2 < param_4)) {
    FUN_1000c000((int *)param_1,0,param_2);
    if (param_3 == (uint *)0x0) {
      puVar2 = FUN_1000f661();
      uVar1 = 0x16;
    }
    else {
      if (param_4 <= param_2) {
        return 0x16;
      }
      puVar2 = FUN_1000f661();
      uVar1 = 0x22;
    }
    *puVar2 = uVar1;
    FUN_1000f38f();
  }
  else {
    FUN_10018bf0(param_1,param_3,(uint)param_4);
    uVar1 = 0;
  }
  return uVar1;
}



byte __cdecl FUN_10014a57(uint param_1)

{
  undefined4 *puVar1;
  
  if (param_1 == 0xfffffffe) {
    puVar1 = FUN_1000f661();
    *puVar1 = 9;
  }
  else {
    if ((-1 < (int)param_1) && (param_1 < DAT_10023f98)) {
      return *(byte *)(*(int *)(&DAT_10023d98 + ((int)param_1 >> 6) * 4) + 0x28 +
                      (param_1 & 0x3f) * 0x30) & 0x40;
    }
    puVar1 = FUN_1000f661();
    *puVar1 = 9;
    FUN_1000f38f();
  }
  return 0;
}



void __cdecl FUN_10014aad(int param_1)

{
  if (param_1 != 0) {
    if (*(undefined **)(param_1 + 0xc) != PTR_DAT_10023734) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0xc));
    }
    if (*(undefined **)(param_1 + 0x10) != PTR_DAT_10023738) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x10));
    }
    if (*(undefined **)(param_1 + 0x14) != PTR_DAT_1002373c) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x14));
    }
    if (*(undefined **)(param_1 + 0x18) != PTR_DAT_10023740) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x18));
    }
    if (*(undefined **)(param_1 + 0x1c) != PTR_DAT_10023744) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x1c));
    }
    if (*(undefined **)(param_1 + 0x20) != PTR_DAT_10023748) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x20));
    }
    if (*(undefined **)(param_1 + 0x24) != PTR_DAT_1002374c) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x24));
    }
    if (*(undefined **)(param_1 + 0x38) != PTR_DAT_10023760) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x38));
    }
    if (*(undefined **)(param_1 + 0x3c) != PTR_DAT_10023764) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x3c));
    }
    if (*(undefined **)(param_1 + 0x40) != PTR_DAT_10023768) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x40));
    }
    if (*(undefined **)(param_1 + 0x44) != PTR_DAT_1002376c) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x44));
    }
    if (*(undefined **)(param_1 + 0x48) != PTR_DAT_10023770) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x48));
    }
    if (*(undefined **)(param_1 + 0x4c) != PTR_DAT_10023774) {
      FUN_1000ed63((int)*(undefined **)(param_1 + 0x4c));
    }
  }
  return;
}



void __cdecl FUN_10014bab(int *param_1)

{
  if (param_1 != (int *)0x0) {
    if ((undefined *)*param_1 != PTR_DAT_10023728) {
      FUN_1000ed63(*param_1);
    }
    if ((undefined *)param_1[1] != PTR_DAT_1002372c) {
      FUN_1000ed63(param_1[1]);
    }
    if ((undefined *)param_1[2] != PTR_DAT_10023730) {
      FUN_1000ed63(param_1[2]);
    }
    if ((undefined *)param_1[0xc] != PTR_DAT_10023758) {
      FUN_1000ed63(param_1[0xc]);
    }
    if ((undefined *)param_1[0xd] != PTR_DAT_1002375c) {
      FUN_1000ed63(param_1[0xd]);
    }
  }
  return;
}



void __cdecl FUN_10014c14(undefined4 *param_1,int param_2)

{
  uint uVar1;
  uint uVar2;
  
  uVar2 = 0;
  uVar1 = ~-(uint)(param_1 + param_2 < param_1) &
          (uint)((int)(param_1 + param_2) + (3 - (int)param_1)) >> 2;
  if (uVar1 != 0) {
    do {
      FUN_1000ed63(*param_1);
      uVar2 = uVar2 + 1;
      param_1 = param_1 + 1;
    } while (uVar2 != uVar1);
  }
  return;
}



void __cdecl FUN_10014c50(undefined4 *param_1)

{
  if (param_1 != (undefined4 *)0x0) {
    FUN_10014c14(param_1,7);
    FUN_10014c14(param_1 + 7,7);
    FUN_10014c14(param_1 + 0xe,0xc);
    FUN_10014c14(param_1 + 0x1a,0xc);
    FUN_10014c14(param_1 + 0x26,2);
    FUN_1000ed63(param_1[0x28]);
    FUN_1000ed63(param_1[0x29]);
    FUN_1000ed63(param_1[0x2a]);
    FUN_10014c14(param_1 + 0x2d,7);
    FUN_10014c14(param_1 + 0x34,7);
    FUN_10014c14(param_1 + 0x3b,0xc);
    FUN_10014c14(param_1 + 0x47,0xc);
    FUN_10014c14(param_1 + 0x53,2);
    FUN_1000ed63(param_1[0x55]);
    FUN_1000ed63(param_1[0x56]);
    FUN_1000ed63(param_1[0x57]);
    FUN_1000ed63(param_1[0x58]);
  }
  return;
}



// WARNING: Function: __alloca_probe_16 replaced with injection: alloca_probe

void __cdecl
FUN_10014d34(int *param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
            undefined4 param_5,int param_6,int param_7)

{
  undefined1 *puVar1;
  int *piVar2;
  int iVar3;
  int *piVar4;
  int iStack_40;
  int iStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  int local_1c;
  int local_18;
  char local_10;
  int local_c;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  uStack_30 = 0x10014d54;
  FUN_1000ceb0(&local_1c,param_1);
  if (param_6 == 0) {
    param_6 = *(int *)(local_18 + 8);
  }
  uStack_30 = 0;
  uStack_34 = param_4;
  uStack_38 = param_3;
  iStack_3c = (uint)(param_7 != 0) * 8 + 1;
  iStack_40 = param_6;
  local_c = MultiByteToWideChar();
  if (local_c == 0) goto LAB_10014e2b;
  puVar1 = (undefined1 *)(local_c * 2);
  if (((uint)(puVar1 + 8) & -(uint)(puVar1 < puVar1 + 8)) == 0) {
    piVar4 = (int *)0x0;
LAB_10014dec:
    if (piVar4 != (int *)0x0) {
      FUN_1000c000(piVar4,0,puVar1);
      iVar3 = MultiByteToWideChar(param_6,1,param_3,param_4,piVar4,local_c);
      if (iVar3 != 0) {
        GetStringTypeW(param_2,piVar4,iVar3,param_5);
      }
    }
  }
  else if ((-(uint)(puVar1 < puVar1 + 8) & (uint)(puVar1 + 8)) < 0x401) {
    piVar2 = &iStack_40;
    piVar4 = &iStack_40;
    if (&stack0x00000000 != (undefined1 *)0x40) {
      iStack_40 = 0xcccc;
LAB_10014de5:
      piVar4 = piVar2 + 2;
      goto LAB_10014dec;
    }
  }
  else {
    piVar2 = (int *)FUN_1000ed9d(-(uint)(puVar1 < puVar1 + 8) & (uint)(puVar1 + 8));
    piVar4 = (int *)0x0;
    if (piVar2 != (undefined4 *)0x0) {
      *piVar2 = 0xdddd;
      goto LAB_10014de5;
    }
  }
  FUN_10012a88((int)piVar4);
LAB_10014e2b:
  if (local_10 != '\0') {
    *(uint *)(local_1c + 0x350) = *(uint *)(local_1c + 0x350) & 0xfffffffd;
  }
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



undefined4 * FUN_10014e51(void)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined4 *puVar3;
  
  puVar2 = (undefined4 *)FUN_1000ee88(0x40,0x30);
  if (puVar2 == (undefined4 *)0x0) {
    puVar2 = (undefined4 *)0x0;
  }
  else if (puVar2 != puVar2 + 0x300) {
    puVar3 = puVar2 + 8;
    do {
      FUN_1001121b(puVar3 + -8,4000,0);
      puVar3[-2] = 0xffffffff;
      *puVar3 = 0;
      puVar3[1] = 0;
      puVar1 = puVar3 + 4;
      puVar3[2] = 0xa0a0000;
      *(undefined1 *)(puVar3 + 3) = 10;
      *(byte *)((int)puVar3 + 0xd) = *(byte *)((int)puVar3 + 0xd) & 0xf8;
      *(undefined1 *)((int)puVar3 + 0xe) = 0;
      puVar3 = puVar3 + 0xc;
    } while (puVar1 != puVar2 + 0x300);
  }
  FUN_1000ed63(0);
  return puVar2;
}



void __cdecl FUN_10014ecb(int param_1)

{
  int iVar1;
  
  if (param_1 != 0) {
    for (iVar1 = param_1; iVar1 != param_1 + 0xc00; iVar1 = iVar1 + 0x30) {
      DeleteCriticalSection(iVar1);
    }
    FUN_1000ed63(param_1);
  }
  return;
}



undefined4 __cdecl FUN_100150d9(int param_1)

{
  ushort uVar1;
  int iVar2;
  int iVar3;
  ushort uVar4;
  ushort *puVar5;
  int local_10;
  int local_c;
  int local_8;
  
  local_10 = 0;
  local_c = 0xe3;
  while( true ) {
    local_8 = 0x55;
    iVar2 = (local_c + local_10) / 2;
    puVar5 = (ushort *)(&PTR_DAT_1001e980)[iVar2 * 2];
    iVar3 = param_1 - (int)puVar5;
    do {
      uVar4 = *(ushort *)(iVar3 + (int)puVar5);
      if ((0x40 < uVar4) && (uVar4 < 0x5b)) {
        uVar4 = uVar4 + 0x20;
      }
      uVar1 = *puVar5;
      if ((0x40 < uVar1) && (uVar1 < 0x5b)) {
        uVar1 = uVar1 + 0x20;
      }
      puVar5 = puVar5 + 1;
      local_8 = local_8 + -1;
    } while (((local_8 != 0) && (uVar4 != 0)) && (uVar4 == uVar1));
    if ((uint)uVar4 == (uint)uVar1) break;
    if ((int)((uint)uVar4 - (uint)uVar1) < 0) {
      local_c = iVar2 + -1;
    }
    else {
      local_10 = iVar2 + 1;
    }
    if (local_c < local_10) {
      return 0xffffffff;
    }
  }
  return *(undefined4 *)(&DAT_1001e984 + iVar2 * 8);
}



undefined4 __cdecl FUN_10015195(int param_1)

{
  uint uVar1;
  
  if (param_1 != 0) {
    uVar1 = FUN_100150d9(param_1);
    if ((-1 < (int)uVar1) && (uVar1 < 0xe4)) {
      return *(undefined4 *)(&DAT_1001d860 + uVar1 * 8);
    }
  }
  return 0;
}



void __cdecl FUN_100151d0(undefined1 *param_1,undefined1 *param_2,int param_3,undefined *param_4)

{
  undefined1 uVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  uint uVar4;
  int iVar5;
  undefined1 *puVar6;
  undefined1 *puVar7;
  
  uVar4 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  for (; puVar2 = param_1, puVar3 = param_1, param_1 < param_2; param_2 = param_2 + -param_3) {
    while (puVar3 = puVar3 + param_3, puVar3 <= param_2) {
      puVar6 = puVar3;
      puVar7 = puVar2;
      _guard_check_icall();
      iVar5 = (*(code *)param_4)(puVar6,puVar7);
      if (0 < iVar5) {
        puVar2 = puVar3;
      }
    }
    iVar5 = param_3;
    puVar3 = param_2;
    if (puVar2 != param_2) {
      for (; iVar5 != 0; iVar5 = iVar5 + -1) {
        puVar6 = puVar3 + 1;
        uVar1 = puVar6[(int)(puVar2 + (-1 - (int)param_2))];
        puVar6[(int)(puVar2 + (-1 - (int)param_2))] = *puVar3;
        *puVar3 = uVar1;
        puVar3 = puVar6;
      }
    }
  }
  FUN_1000ae71(uVar4 ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_10015270(undefined1 *param_1,undefined1 *param_2,int param_3)

{
  undefined1 *puVar1;
  undefined1 uVar2;
  undefined1 *puVar3;
  
  puVar3 = param_2;
  if (param_1 != param_2) {
    for (; param_3 != 0; param_3 = param_3 + -1) {
      puVar1 = puVar3 + 1;
      uVar2 = puVar1[(int)(param_1 + (-1 - (int)param_2))];
      puVar1[(int)(param_1 + (-1 - (int)param_2))] = *puVar3;
      *puVar3 = uVar2;
      puVar3 = puVar1;
    }
  }
  return;
}



void __cdecl FUN_100152b0(undefined1 *param_1,uint param_2,uint param_3,undefined *param_4)

{
  undefined1 uVar1;
  undefined4 *puVar2;
  int iVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  undefined1 *puVar6;
  uint uVar7;
  undefined1 *puVar8;
  undefined1 *local_118;
  undefined1 *local_114;
  undefined1 *local_110;
  int local_10c;
  undefined1 *local_108;
  undefined4 auStack_f8 [30];
  undefined4 auStack_80 [30];
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  local_108 = param_1;
  if ((((param_1 == (undefined1 *)0x0) && (param_2 != 0)) || (param_3 == 0)) ||
     (param_4 == (undefined *)0x0)) {
    puVar2 = FUN_1000f661();
    *puVar2 = 0x16;
    FUN_1000f38f();
    FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
    return;
  }
  local_10c = 0;
  if (param_2 < 2) {
LAB_1001563a:
    FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
    return;
  }
  puVar4 = param_1 + (param_2 - 1) * param_3;
LAB_10015335:
  while (uVar7 = (uint)((int)puVar4 - (int)local_108) / param_3 + 1, 8 < uVar7) {
    puVar6 = local_108 + (uVar7 >> 1) * param_3;
    puVar5 = local_108;
    puVar8 = puVar6;
    _guard_check_icall();
    iVar3 = (*(code *)param_4)(puVar5,puVar8);
    if (0 < iVar3) {
      FUN_10015270(local_108,puVar6,param_3);
    }
    puVar5 = local_108;
    puVar8 = puVar4;
    _guard_check_icall();
    iVar3 = (*(code *)param_4)(puVar5,puVar8);
    if (0 < iVar3) {
      FUN_10015270(local_108,puVar4,param_3);
    }
    puVar5 = puVar6;
    puVar8 = puVar4;
    _guard_check_icall();
    iVar3 = (*(code *)param_4)(puVar5,puVar8);
    local_110 = local_108;
    local_118 = puVar4;
    local_114 = puVar6;
    if (0 < iVar3) {
      FUN_10015270(puVar6,puVar4,param_3);
    }
LAB_10015400:
    if (local_110 < puVar6) {
      do {
        local_110 = local_110 + param_3;
        if (puVar6 <= local_110) goto LAB_10015441;
        puVar5 = local_110;
        puVar8 = puVar6;
        _guard_check_icall();
        iVar3 = (*(code *)param_4)(puVar5,puVar8);
      } while (iVar3 < 1);
      if (puVar6 <= local_110) goto LAB_10015441;
    }
    else {
LAB_10015441:
      do {
        local_110 = local_110 + param_3;
        if (puVar4 < local_110) break;
        puVar5 = local_110;
        puVar8 = puVar6;
        _guard_check_icall();
        iVar3 = (*(code *)param_4)(puVar5,puVar8);
      } while (iVar3 < 1);
    }
    do {
      local_118 = local_118 + -param_3;
      if (local_118 <= puVar6) break;
      puVar5 = local_118;
      puVar8 = puVar6;
      _guard_check_icall();
      iVar3 = (*(code *)param_4)(puVar5,puVar8);
    } while (0 < iVar3);
    if (local_110 <= local_118) {
      puVar5 = local_118;
      uVar7 = param_3;
      if (local_110 != local_118) {
        do {
          puVar6 = puVar5 + 1;
          uVar1 = puVar6[(int)(local_110 + (-1 - (int)local_118))];
          puVar6[(int)(local_110 + (-1 - (int)local_118))] = *puVar5;
          *puVar5 = uVar1;
          uVar7 = uVar7 - 1;
          puVar5 = puVar6;
          puVar6 = local_114;
        } while (uVar7 != 0);
      }
      if (puVar6 == local_118) {
        local_114 = local_110;
        puVar6 = local_110;
      }
      goto LAB_10015400;
    }
    local_118 = local_118 + param_3;
    if (puVar6 < local_118) {
      do {
        local_118 = local_118 + -param_3;
        if (local_118 <= puVar6) goto LAB_10015551;
        puVar5 = local_118;
        puVar8 = puVar6;
        _guard_check_icall();
        iVar3 = (*(code *)param_4)(puVar5,puVar8);
      } while (iVar3 == 0);
      if (local_118 <= puVar6) goto LAB_10015551;
    }
    else {
LAB_10015551:
      do {
        local_118 = local_118 + -param_3;
        if (local_118 <= local_108) break;
        puVar5 = local_118;
        puVar8 = puVar6;
        _guard_check_icall();
        iVar3 = (*(code *)param_4)(puVar5,puVar8);
      } while (iVar3 == 0);
    }
    if ((int)local_118 - (int)local_108 < (int)puVar4 - (int)local_110) goto LAB_100155cb;
    if (local_108 < local_118) {
      auStack_f8[local_10c] = local_108;
      auStack_80[local_10c] = local_118;
      local_10c = local_10c + 1;
    }
    local_108 = local_110;
    if (puVar4 <= local_110) goto LAB_10015612;
  }
  FUN_100151d0(local_108,puVar4,param_3,param_4);
  goto LAB_10015612;
LAB_100155cb:
  if (local_110 < puVar4) {
    auStack_f8[local_10c] = local_110;
    auStack_80[local_10c] = puVar4;
    local_10c = local_10c + 1;
  }
  puVar4 = local_118;
  if (local_118 <= local_108) {
LAB_10015612:
    local_10c = local_10c + -1;
    if (-1 < local_10c) {
      local_108 = (undefined1 *)auStack_f8[local_10c];
      puVar4 = (undefined1 *)auStack_80[local_10c];
      goto LAB_10015335;
    }
    goto LAB_1001563a;
  }
  goto LAB_10015335;
}



undefined4 __cdecl FUN_1001564a(char *param_1,int param_2,int param_3,int param_4)

{
  char cVar1;
  undefined4 *puVar2;
  int iVar3;
  int iVar4;
  char *pcVar5;
  undefined4 uVar6;
  
  if (param_4 == 0) {
    if (param_1 == (char *)0x0) {
      if (param_2 == 0) {
        return 0;
      }
    }
    else {
LAB_1001566c:
      if (param_2 != 0) {
        if (param_4 == 0) {
          *param_1 = '\0';
          return 0;
        }
        if (param_3 != 0) {
          iVar3 = param_4;
          iVar4 = param_2;
          pcVar5 = param_1;
          if (param_4 == -1) {
            do {
              cVar1 = pcVar5[param_3 - (int)param_1];
              *pcVar5 = cVar1;
              pcVar5 = pcVar5 + 1;
              if (cVar1 == '\0') break;
              iVar4 = iVar4 + -1;
            } while (iVar4 != 0);
          }
          else {
            do {
              cVar1 = pcVar5[param_3 - (int)param_1];
              *pcVar5 = cVar1;
              pcVar5 = pcVar5 + 1;
              if ((cVar1 == '\0') || (iVar4 = iVar4 + -1, iVar4 == 0)) break;
              iVar3 = iVar3 + -1;
            } while (iVar3 != 0);
            if (iVar3 == 0) {
              *pcVar5 = '\0';
            }
          }
          if (iVar4 != 0) {
            return 0;
          }
          if (param_4 == -1) {
            param_1[param_2 + -1] = '\0';
            return 0x50;
          }
          *param_1 = '\0';
          puVar2 = FUN_1000f661();
          uVar6 = 0x22;
          goto LAB_1001568c;
        }
        *param_1 = '\0';
      }
    }
  }
  else if (param_1 != (char *)0x0) goto LAB_1001566c;
  puVar2 = FUN_1000f661();
  uVar6 = 0x16;
LAB_1001568c:
  *puVar2 = uVar6;
  FUN_1000f38f();
  return uVar6;
}



void __cdecl FUN_100156fb(char *param_1,int param_2,int param_3,int param_4)

{
  FUN_1001564a(param_1,param_2,param_3,param_4);
  return;
}



byte * __cdecl FUN_10015710(byte *param_1,byte *param_2)

{
  byte bVar1;
  byte *pbVar2;
  byte abStack_28 [32];
  
  abStack_28[0x1c] = 0;
  abStack_28[0x1d] = 0;
  abStack_28[0x1e] = 0;
  abStack_28[0x1f] = 0;
  abStack_28[0x18] = 0;
  abStack_28[0x19] = 0;
  abStack_28[0x1a] = 0;
  abStack_28[0x1b] = 0;
  abStack_28[0x14] = 0;
  abStack_28[0x15] = 0;
  abStack_28[0x16] = 0;
  abStack_28[0x17] = 0;
  abStack_28[0x10] = 0;
  abStack_28[0x11] = 0;
  abStack_28[0x12] = 0;
  abStack_28[0x13] = 0;
  abStack_28[0xc] = 0;
  abStack_28[0xd] = 0;
  abStack_28[0xe] = 0;
  abStack_28[0xf] = 0;
  abStack_28[8] = 0;
  abStack_28[9] = 0;
  abStack_28[10] = 0;
  abStack_28[0xb] = 0;
  abStack_28[4] = 0;
  abStack_28[5] = 0;
  abStack_28[6] = 0;
  abStack_28[7] = 0;
  abStack_28[0] = 0;
  abStack_28[1] = 0;
  abStack_28[2] = 0;
  abStack_28[3] = 0;
  while( true ) {
    bVar1 = *param_2;
    if (bVar1 == 0) break;
    param_2 = param_2 + 1;
    abStack_28[(int)(uint)bVar1 >> 3] = abStack_28[(int)(uint)bVar1 >> 3] | '\x01' << (bVar1 & 7);
  }
  do {
    pbVar2 = param_1;
    bVar1 = *pbVar2;
    if (bVar1 == 0) {
      return (byte *)0x0;
    }
    param_1 = pbVar2 + 1;
  } while ((abStack_28[(int)(uint)bVar1 >> 3] >> (bVar1 & 7) & 1) == 0);
  return pbVar2;
}



void __cdecl FUN_10015750(byte *param_1,byte *param_2)

{
  FUN_10015767(param_1,param_2,(int *)0x0);
  return;
}



byte * __cdecl FUN_10015767(byte *param_1,byte *param_2,int *param_3)

{
  undefined4 *puVar1;
  byte *pbVar2;
  int local_14 [2];
  int local_c;
  char local_8;
  
  if (param_1 == (byte *)0x0) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  else if (param_2 == (byte *)0x0) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
  }
  else if (param_1 < param_2) {
    FUN_1000ceb0(local_14,param_3);
    if (*(int *)(local_c + 8) != 0) {
      pbVar2 = param_2 + -1;
      do {
        pbVar2 = pbVar2 + -1;
        if (pbVar2 < param_1) break;
      } while ((*(byte *)(*pbVar2 + 0x19 + local_c) & 4) != 0);
      param_2 = param_2 + -((int)param_2 - (int)pbVar2 & 1U);
    }
    if (local_8 != '\0') {
      *(uint *)(local_14[0] + 0x350) = *(uint *)(local_14[0] + 0x350) & 0xfffffffd;
      return param_2 + -1;
    }
    return param_2 + -1;
  }
  return (byte *)0x0;
}



undefined4 __cdecl FUN_10015803(int param_1)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  
  if (param_1 == 0) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x16;
    FUN_1000f38f();
    return 0xffffffff;
  }
  uVar2 = HeapSize(DAT_100241ec,0,param_1);
  return uVar2;
}



int __cdecl FUN_10015836(int param_1,uint param_2)

{
  int iVar1;
  undefined4 *puVar2;
  
  if (param_1 == 0) {
    iVar1 = FUN_1000ed9d(param_2);
  }
  else {
    if (param_2 == 0) {
      FUN_1000ed63(param_1);
    }
    else {
      if (param_2 < 0xffffffe1) {
        do {
          iVar1 = HeapReAlloc(DAT_100241ec,0,param_1,param_2);
          if (iVar1 != 0) {
            return iVar1;
          }
          iVar1 = FUN_100126e9();
        } while ((iVar1 != 0) && (iVar1 = FUN_1000de21(param_2), iVar1 != 0));
      }
      puVar2 = FUN_1000f661();
      *puVar2 = 0xc;
    }
    iVar1 = 0;
  }
  return iVar1;
}



void __cdecl FUN_1001589f(char *param_1,int param_2)

{
  char cVar1;
  int iVar2;
  
  iVar2 = 0;
  cVar1 = *param_1;
  while ((cVar1 != '\0' && (iVar2 != param_2))) {
    iVar2 = iVar2 + 1;
    cVar1 = param_1[iVar2];
  }
  return;
}



undefined4 __cdecl FUN_100158bb(uint *param_1)

{
  uint uVar1;
  
  uVar1 = FUN_100169cd();
  *param_1 = uVar1;
  uVar1 = FUN_10016a10();
  param_1[1] = uVar1;
  return 0;
}



undefined4 __cdecl FUN_100158d8(uint *param_1)

{
  undefined4 uVar1;
  uint local_c;
  uint local_8;
  
  local_c = 0;
  local_8 = 0;
  FUN_10016ab8(*param_1);
  FUN_10016b38(param_1[1]);
  FUN_100158bb(&local_c);
  if ((*param_1 == local_c) && (param_1[1] == local_8)) {
    uVar1 = 0;
  }
  else {
    uVar1 = 1;
  }
  return uVar1;
}



undefined4 __cdecl FUN_10015921(uint *param_1)

{
  int iVar1;
  uint local_c;
  uint local_8;
  
  local_c = 0;
  local_8 = 0;
  iVar1 = FUN_100158bb(&local_c);
  if (iVar1 == 0) {
    param_1[1] = local_8;
    *param_1 = local_c;
    local_c = local_c | 0x1f;
    iVar1 = FUN_100158d8(&local_c);
    if (iVar1 == 0) {
      FUN_10016bb8();
      return 0;
    }
  }
  return 1;
}



void FUN_100159b0(void)

{
  ushort in_FPUControlWord;
  float10 in_ST0;
  double dVar1;
  
  if ((DAT_10024248 != 0) && ((MXCSR & 0x7f80) == 0x1f80 && (in_FPUControlWord & 0x7f) == 0x7f)) {
    FUN_10016cb0();
    return;
  }
  dVar1 = (double)in_ST0;
  FUN_100173c8(SUB84(dVar1,0),(uint)((ulonglong)dVar1 >> 0x20));
  FUN_10015a08(SUB84(dVar1,0),(uint)((ulonglong)dVar1 >> 0x20));
  return;
}



uint __thiscall FUN_100159ff(void *this,int param_1,uint param_2)

{
  uint uVar1;
  uint uVar2;
  uint extraout_EAX;
  undefined1 in_ZF;
  ushort in_FPUControlWord;
  undefined4 unaff_retaddr;
  
  uVar2 = FUN_10017385(this,(int)&param_1);
  if ((bool)in_ZF) {
    if (((uVar2 & 0xfffff) != 0) || (param_1 != 0)) {
      uVar2 = FUN_1001736c();
      goto LAB_10015aa1;
    }
    uVar1 = 0;
  }
  else {
    uVar1 = param_2;
    uVar2 = param_2;
    if ((((param_2 & 0x7ff00000) == 0) && ((param_2 & 0xfffff) == 0)) && (param_1 == 0)) {
      uVar2 = 2;
      goto LAB_10015aa1;
    }
  }
  if ((uVar2 & 0x80000000) == 0) {
    if (DAT_10024214 != 0) {
      return uVar1;
    }
    uVar2 = FUN_100173eb("log10",0x1b,unaff_retaddr,param_1,param_2);
    return uVar2;
  }
  uVar2 = 1;
LAB_10015aa1:
  if (DAT_10024214 != 0) {
    return uVar2;
  }
  FUN_100174e7("log10",0x1b,in_FPUControlWord,unaff_retaddr,param_1,param_2);
  return extraout_EAX;
}



uint __cdecl FUN_10015a08(int param_1,uint param_2)

{
  uint uVar1;
  uint in_EAX;
  uint uVar2;
  uint extraout_EAX;
  bool in_ZF;
  ushort in_FPUControlWord;
  undefined4 unaff_retaddr;
  
  if (in_ZF) {
    if (((in_EAX & 0xfffff) != 0) || (param_1 != 0)) {
      uVar2 = FUN_1001736c();
      goto LAB_10015aa1;
    }
    uVar2 = 0;
    uVar1 = in_EAX;
  }
  else {
    uVar2 = param_2;
    uVar1 = param_2;
    if ((((param_2 & 0x7ff00000) == 0) && ((param_2 & 0xfffff) == 0)) && (param_1 == 0)) {
      uVar2 = 2;
      goto LAB_10015aa1;
    }
  }
  if ((uVar1 & 0x80000000) == 0) {
    if (DAT_10024214 != 0) {
      return uVar2;
    }
    uVar2 = FUN_100173eb("log10",0x1b,unaff_retaddr,param_1,param_2);
    return uVar2;
  }
  uVar2 = 1;
LAB_10015aa1:
  if (DAT_10024214 != 0) {
    return uVar2;
  }
  FUN_100174e7("log10",0x1b,in_FPUControlWord,unaff_retaddr,param_1,param_2);
  return extraout_EAX;
}



float10 __cdecl FUN_10015ac0(double param_1)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  ushort in_FPUControlWord;
  float10 fVar4;
  double dVar5;
  ulonglong uVar6;
  
  if ((DAT_10024248 == 0) || ((MXCSR & 0x7f80) != 0x1f80 || (in_FPUControlWord & 0x7f) != 0x7f)) {
    uVar2 = FUN_10017ab4();
    if ((param_1._6_2_ & 0x7ff0) == 0x7ff0) {
      iVar3 = FUN_100185cd(SUB84(param_1,0),(uint)((ulonglong)param_1 >> 0x20));
      if (iVar3 - 1U < 3) {
        FUN_10017ab4();
        return (float10)param_1;
      }
      dVar5 = param_1 + 1.0;
      uVar1 = 8;
    }
    else {
      fVar4 = FUN_10017ded(param_1);
      dVar5 = (double)fVar4;
      if (((float10)param_1 == fVar4) || ((uVar2 & 0x20) != 0)) {
        FUN_10017ab4();
        return (float10)dVar5;
      }
      dVar5 = (double)fVar4;
      uVar1 = 0x10;
    }
    fVar4 = (float10)FUN_10017e37(uVar1,0xc,param_1,dVar5,uVar2);
    return fVar4;
  }
  uVar2 = (uint)((ulonglong)param_1 >> 0x20);
  uVar1 = uVar2 >> 0x14;
  uVar6 = (ulonglong)(0x433 - (uVar2 >> 0x14 & 0x7ff));
  if ((uVar1 & 0x800) == 0) {
    dVar5 = (double)(((ulonglong)param_1 >> uVar6) << uVar6);
    if (uVar1 < 0x3ff) {
      return (float10)(double)(-(ulonglong)(0.0 < param_1) & 0x3ff0000000000000);
    }
    if (uVar1 < 0x433) {
      return (float10)(dVar5 + (double)(-(ulonglong)(dVar5 < param_1) & 0x3ff0000000000000));
    }
  }
  else {
    if (uVar1 < 0xbff) {
      return (float10)-0.0;
    }
    if (uVar1 < 0xc33) {
      return (float10)(double)(((ulonglong)param_1 >> uVar6) << uVar6);
    }
  }
  if (NAN(param_1)) {
    FUN_10017523(&param_1,&param_1,&param_1,0x3ec);
  }
  return (float10)param_1;
}



void __cdecl FUN_10015bdd(undefined4 *param_1,uint param_2,byte *param_3,int param_4)

{
  byte bVar1;
  undefined4 uVar2;
  int iVar3;
  undefined4 uVar4;
  int iVar5;
  uint uVar6;
  int iVar7;
  byte *pbVar8;
  byte *pbVar9;
  uint uVar10;
  uint local_24;
  undefined2 local_20;
  ushort local_1c [2];
  undefined1 local_18 [8];
  byte local_10;
  undefined1 local_f;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  iVar5 = (int)param_2 >> 6;
  iVar7 = (param_2 & 0x3f) * 0x30;
  uVar4 = *(undefined4 *)(*(int *)(&DAT_10023d98 + iVar5 * 4) + 0x18 + iVar7);
  uVar2 = GetConsoleCP();
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  pbVar8 = param_3;
joined_r0x10015c3a:
  if (param_3 + param_4 <= pbVar8) {
LAB_10015d7d:
    FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
    return;
  }
  local_1c[0] = 0;
  local_20 = CONCAT11(*pbVar8,(undefined1)local_20);
  iVar3 = *(int *)(&DAT_10023d98 + iVar5 * 4);
  bVar1 = *(byte *)(iVar3 + 0x2d + iVar7);
  if ((bVar1 & 4) == 0) {
    iVar3 = FUN_100126ef();
    if ((*(ushort *)(iVar3 + (uint)*pbVar8 * 2) & 0x8000) == 0) {
      uVar10 = 1;
      pbVar9 = pbVar8;
      goto LAB_10015cb1;
    }
    if (param_3 + param_4 <= pbVar8) {
      *(byte *)(*(int *)(&DAT_10023d98 + iVar5 * 4) + 0x2e + iVar7) = *pbVar8;
      pbVar8 = (byte *)(*(int *)(&DAT_10023d98 + iVar5 * 4) + 0x2d + iVar7);
      *pbVar8 = *pbVar8 | 4;
      param_1[1] = param_1[1] + 1;
      goto LAB_10015d7d;
    }
    iVar3 = FUN_1000f7b5(local_1c,pbVar8,2);
    if (iVar3 == -1) goto LAB_10015d7d;
    pbVar8 = pbVar8 + 1;
  }
  else {
    local_10 = *(byte *)(iVar3 + 0x2e + iVar7);
    uVar6 = CONCAT11(*pbVar8,bVar1) & 0xfffffffb;
    uVar10 = 2;
    local_f = (undefined1)(uVar6 >> 8);
    *(char *)(iVar3 + 0x2d + iVar7) = (char)uVar6;
    pbVar9 = &local_10;
LAB_10015cb1:
    iVar3 = FUN_1000f7b5(local_1c,pbVar9,uVar10);
    if (iVar3 == -1) goto LAB_10015d7d;
  }
  pbVar8 = pbVar8 + 1;
  uVar10 = WideCharToMultiByte(uVar2,0,local_1c,1,local_18,5,0,0);
  if (uVar10 != 0) {
    iVar3 = WriteFile(uVar4,local_18,uVar10,&local_24,0);
    if (iVar3 == 0) goto LAB_10015d75;
    param_1[1] = pbVar8 + (param_1[2] - (int)param_3);
    if (uVar10 <= local_24) goto code_r0x10015d17;
  }
  goto LAB_10015d7d;
code_r0x10015d17:
  if (local_20._1_1_ == '\n') {
    local_20 = 0xd;
    iVar3 = WriteFile(uVar4,&local_20,1,&local_24,0);
    if (iVar3 == 0) {
LAB_10015d75:
      uVar4 = GetLastError();
      *param_1 = uVar4;
      goto LAB_10015d7d;
    }
    if (local_24 == 0) goto LAB_10015d7d;
    param_1[2] = param_1[2] + 1;
    param_1[1] = param_1[1] + 1;
  }
  goto joined_r0x10015c3a;
}



undefined4 * __cdecl FUN_10015d90(undefined4 *param_1,short *param_2,int param_3)

{
  short sVar1;
  short sVar2;
  short *psVar3;
  undefined4 uVar4;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  psVar3 = (short *)(param_3 + (int)param_2);
  while( true ) {
    if (psVar3 <= param_2) {
      return param_1;
    }
    sVar2 = *param_2;
    sVar1 = FUN_100177f4(sVar2);
    if (sVar1 != sVar2) break;
    param_1[1] = param_1[1] + 2;
    if (sVar2 == 10) {
      sVar2 = FUN_100177f4(0xd);
      if (sVar2 != 0xd) break;
      param_1[1] = param_1[1] + 1;
      param_1[2] = param_1[2] + 1;
    }
    param_2 = param_2 + 1;
  }
  uVar4 = GetLastError();
  *param_1 = uVar4;
  return param_1;
}



bool __cdecl FUN_10015dfd(uint param_1)

{
  byte bVar1;
  undefined3 extraout_var;
  undefined4 *puVar2;
  int iVar3;
  int iVar4;
  bool bVar5;
  undefined1 local_8 [4];
  
  bVar1 = FUN_10014a57(param_1);
  if (CONCAT31(extraout_var,bVar1) == 0) {
    bVar5 = false;
  }
  else {
    iVar4 = (int)param_1 >> 6;
    iVar3 = (param_1 & 0x3f) * 0x30;
    if (((*(byte *)(*(int *)(&DAT_10023d98 + iVar4 * 4) + 0x28 + iVar3) & 0x80) == 0) ||
       ((puVar2 = FUN_1000ff89(), *(int *)(puVar2[0x13] + 0xa8) == 0 &&
        (*(char *)(*(int *)(&DAT_10023d98 + iVar4 * 4) + 0x29 + iVar3) == '\0')))) {
      bVar5 = false;
    }
    else {
      iVar3 = GetConsoleMode(*(undefined4 *)(*(int *)(&DAT_10023d98 + iVar4 * 4) + 0x18 + iVar3),
                             local_8);
      bVar5 = iVar3 != 0;
    }
  }
  return bVar5;
}



void __cdecl FUN_10015e73(undefined4 *param_1,uint param_2,char *param_3,int param_4)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  uint unaff_EBX;
  char *pcVar4;
  uint local_1410;
  char *local_140c;
  char local_1408 [5092];
  undefined4 uStack_24;
  char *pcStack_20;
  uint uStack_1c;
  uint *puStack_18;
  undefined4 uStack_14;
  
  FUN_10018bc0();
  uVar3 = *(undefined4 *)
           (*(int *)(&DAT_10023d98 + ((int)param_2 >> 6) * 4) + 0x18 + (param_2 & 0x3f) * 0x30);
  *param_1 = 0;
  local_140c = param_3 + param_4;
  param_1[1] = 0;
  param_1[2] = 0;
  do {
    if (local_140c <= param_3) break;
    pcVar4 = local_1408;
    do {
      if (local_140c <= param_3) break;
      cVar1 = *param_3;
      param_3 = param_3 + 1;
      if (cVar1 == '\n') {
        param_1[2] = param_1[2] + 1;
        *pcVar4 = '\r';
        pcVar4 = pcVar4 + 1;
      }
      *pcVar4 = cVar1;
      pcVar4 = pcVar4 + 1;
    } while (pcVar4 < &stack0xfffffff7);
    puStack_18 = &local_1410;
    uStack_14 = 0;
    pcStack_20 = local_1408;
    builtin_strncpy(local_1408 + 0x13e0,"\x14_\x01\x10",4);
    uStack_24 = uVar3;
    uStack_1c = (int)pcVar4 - (int)local_1408;
    iVar2 = WriteFile();
    if (iVar2 == 0) {
      uStack_14 = 0x10015f3d;
      uVar3 = GetLastError();
      *param_1 = uVar3;
      break;
    }
    param_1[1] = param_1[1] + local_1410;
  } while ((uint)((int)pcVar4 - (int)local_1408) <= local_1410);
  FUN_1000ae71(unaff_EBX ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_10015f54(undefined4 *param_1,uint param_2,short *param_3,int param_4)

{
  short sVar1;
  int iVar2;
  undefined4 uVar3;
  uint unaff_EBX;
  short *psVar4;
  uint local_1410;
  short *local_140c;
  short local_1408 [2546];
  undefined4 uStack_24;
  short *psStack_20;
  uint uStack_1c;
  uint *puStack_18;
  undefined4 uStack_14;
  
  FUN_10018bc0();
  uVar3 = *(undefined4 *)
           (*(int *)(&DAT_10023d98 + ((int)param_2 >> 6) * 4) + 0x18 + (param_2 & 0x3f) * 0x30);
  local_140c = (short *)(param_4 + (int)param_3);
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  do {
    if (local_140c <= param_3) break;
    psVar4 = local_1408;
    do {
      if (local_140c <= param_3) break;
      sVar1 = *param_3;
      param_3 = param_3 + 1;
      if (sVar1 == 10) {
        param_1[2] = param_1[2] + 2;
        *psVar4 = 0xd;
        psVar4 = psVar4 + 1;
      }
      *psVar4 = sVar1;
      psVar4 = psVar4 + 1;
    } while (psVar4 < &stack0xfffffff6);
    puStack_18 = &local_1410;
    uStack_14 = 0;
    psStack_20 = local_1408;
    local_1408[0x9f0] = 0x6004;
    local_1408[0x9f1] = 0x1001;
    uStack_24 = uVar3;
    uStack_1c = (int)psVar4 - (int)local_1408;
    iVar2 = WriteFile();
    if (iVar2 == 0) {
      uStack_14 = 0x1001602d;
      uVar3 = GetLastError();
      *param_1 = uVar3;
      break;
    }
    param_1[1] = param_1[1] + local_1410;
  } while ((uint)((int)psVar4 - (int)local_1408) <= local_1410);
  FUN_1000ae71(unaff_EBX ^ (uint)&stack0xfffffffc);
  return;
}



void __cdecl FUN_10016042(undefined4 *param_1,uint param_2,short *param_3,int param_4)

{
  short sVar1;
  int iVar2;
  short *psVar3;
  uint uVar4;
  int iVar5;
  undefined4 uVar6;
  uint unaff_EBX;
  uint uVar7;
  short *psVar8;
  int local_1414;
  short *local_1410;
  undefined1 local_140c [3416];
  short local_6b4 [838];
  short *psStack_28;
  int iStack_24;
  undefined1 *puStack_20;
  int iStack_1c;
  int *piStack_18;
  undefined4 uStack_14;
  
  FUN_10018bc0();
  iVar2 = *(int *)(*(int *)(&DAT_10023d98 + ((int)param_2 >> 6) * 4) + 0x18 +
                  (param_2 & 0x3f) * 0x30);
  local_1410 = (short *)(param_4 + (int)param_3);
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  psVar8 = param_3;
  if (param_3 < local_1410) {
    do {
      uVar7 = 0;
      psVar3 = local_6b4;
      do {
        if (local_1410 <= psVar8) break;
        sVar1 = *psVar8;
        psVar8 = psVar8 + 1;
        if (sVar1 == 10) {
          *psVar3 = 0xd;
          psVar3 = psVar3 + 1;
        }
        *psVar3 = sVar1;
        psVar3 = psVar3 + 1;
      } while (psVar3 < &stack0xfffffff4);
      uStack_14 = 0;
      piStack_18 = (int *)0x0;
      iStack_1c = 0xd55;
      puStack_20 = local_140c;
      psStack_28 = local_6b4;
      iStack_24 = (int)psVar3 - (int)psStack_28 >> 1;
      local_6b4[0x344] = 0;
      local_6b4[0x345] = 0;
      local_6b4[0x342] = -0x217;
      local_6b4[0x343] = 0;
      local_6b4[0x340] = 0x60fb;
      local_6b4[0x341] = 0x1001;
      uVar4 = WideCharToMultiByte();
      if (uVar4 == 0) {
LAB_10016154:
        uStack_14 = 0x1001615a;
        uVar6 = GetLastError();
        *param_1 = uVar6;
        break;
      }
      do {
        uStack_14 = 0;
        piStack_18 = &local_1414;
        iStack_1c = uVar4 - uVar7;
        puStack_20 = local_140c + uVar7;
        psStack_28 = (short *)0x10016129;
        iStack_24 = iVar2;
        iVar5 = WriteFile();
        if (iVar5 == 0) goto LAB_10016154;
        uVar7 = uVar7 + local_1414;
      } while (uVar7 < uVar4);
      param_1[1] = (int)psVar8 - (int)param_3;
    } while (psVar8 < local_1410);
  }
  FUN_1000ae71(unaff_EBX ^ (uint)&stack0xfffffffc);
  return;
}



uint __cdecl FUN_1001672a(uint param_1)

{
  uint uVar1;
  
  uVar1 = 0;
  if ((param_1 & 0x7e80) != 0) {
    if ((char)param_1 < '\0') {
      uVar1 = 0x10;
    }
    if ((param_1 & 0x200) != 0) {
      uVar1 = uVar1 | 8;
    }
    if ((param_1 & 0x400) != 0) {
      uVar1 = uVar1 | 4;
    }
    if ((param_1 & 0x800) != 0) {
      uVar1 = uVar1 | 2;
    }
    if ((param_1 & 0x1000) != 0) {
      uVar1 = uVar1 | 1;
    }
    if ((param_1 & 0x6000) == 0x6000) {
      uVar1 = uVar1 | 0x300;
    }
    else if ((param_1 & 0x4000) == 0) {
      if ((param_1 & 0x2000) != 0) {
        uVar1 = uVar1 | 0x200;
      }
    }
    else {
      uVar1 = uVar1 | 0x100;
    }
  }
  return uVar1;
}



uint __cdecl FUN_100167a7(uint param_1)

{
  uint uVar1;
  
  uVar1 = 0;
  if ((param_1 & 0xc3d) != 0) {
    if ((param_1 & 1) != 0) {
      uVar1 = 0x10;
    }
    if ((param_1 & 4) != 0) {
      uVar1 = uVar1 | 8;
    }
    if ((param_1 & 8) != 0) {
      uVar1 = uVar1 | 4;
    }
    if ((param_1 & 0x10) != 0) {
      uVar1 = uVar1 | 2;
    }
    if ((param_1 & 0x20) != 0) {
      uVar1 = uVar1 | 1;
    }
    if ((param_1 & 0xc00) == 0xc00) {
      uVar1 = uVar1 | 0x300;
    }
    else if ((param_1 & 0x800) == 0) {
      if ((param_1 & 0x400) != 0) {
        uVar1 = uVar1 | 0x200;
      }
    }
    else {
      uVar1 = uVar1 | 0x100;
    }
  }
  return uVar1;
}



uint __cdecl FUN_1001681a(uint param_1)

{
  uint uVar1;
  
  uVar1 = 0;
  if ((param_1 & 799) != 0) {
    uVar1 = (uint)((param_1 & 0x10) != 0);
    if ((param_1 & 8) != 0) {
      uVar1 = uVar1 | 4;
    }
    if ((param_1 & 4) != 0) {
      uVar1 = uVar1 | 8;
    }
    if ((param_1 & 2) != 0) {
      uVar1 = uVar1 | 0x10;
    }
    if ((param_1 & 1) != 0) {
      uVar1 = uVar1 | 0x20;
    }
    if ((param_1 & 0x300) == 0x300) {
      uVar1 = uVar1 | 0xc00;
    }
    else if ((param_1 & 0x200) == 0) {
      if ((param_1 & 0x100) != 0) {
        uVar1 = uVar1 | 0x800;
      }
    }
    else {
      uVar1 = uVar1 | 0x400;
    }
  }
  return uVar1;
}



uint __cdecl FUN_1001688b(uint param_1)

{
  uint uVar1;
  
  uVar1 = 0;
  if ((param_1 & 799) != 0) {
    if ((param_1 & 0x10) != 0) {
      uVar1 = 0x80;
    }
    if ((param_1 & 8) != 0) {
      uVar1 = uVar1 | 0x200;
    }
    if ((param_1 & 4) != 0) {
      uVar1 = uVar1 | 0x400;
    }
    if ((param_1 & 2) != 0) {
      uVar1 = uVar1 | 0x800;
    }
    if ((param_1 & 1) != 0) {
      uVar1 = uVar1 | 0x1000;
    }
    if ((param_1 & 0x300) == 0x300) {
      uVar1 = uVar1 | 0x6000;
    }
    else if ((param_1 & 0x200) == 0) {
      if ((param_1 & 0x100) != 0) {
        uVar1 = uVar1 | 0x4000;
      }
    }
    else {
      uVar1 = uVar1 | 0x2000;
    }
  }
  return uVar1;
}



byte __cdecl FUN_1001690b(uint param_1)

{
  byte bVar1;
  
  bVar1 = 0;
  if ((param_1 & 0x1f) != 0) {
    bVar1 = (param_1 & 0x10000010) == 0x10000010;
    if ((param_1 & 0x8000008) == 0x8000008) {
      bVar1 = bVar1 | 4;
    }
    if ((param_1 & 0x4000004) == 0x4000004) {
      bVar1 = bVar1 | 8;
    }
    if ((param_1 & 0x2000002) == 0x2000002) {
      bVar1 = bVar1 | 0x10;
    }
    if ((param_1 & 0x1000001) == 0x1000001) {
      bVar1 = bVar1 | 0x20;
    }
  }
  return bVar1;
}



byte __cdecl FUN_1001696c(uint param_1)

{
  byte bVar1;
  
  bVar1 = 0;
  if ((param_1 & 0x1f) != 0) {
    bVar1 = (param_1 & 0x100010) == 0x100010;
    if ((param_1 & 0x80008) == 0x80008) {
      bVar1 = bVar1 | 4;
    }
    if ((param_1 & 0x40004) == 0x40004) {
      bVar1 = bVar1 | 8;
    }
    if ((param_1 & 0x20002) == 0x20002) {
      bVar1 = bVar1 | 0x10;
    }
    if ((param_1 & 0x10001) == 0x10001) {
      bVar1 = bVar1 | 0x20;
    }
  }
  return bVar1;
}



uint FUN_100169cd(void)

{
  uint uVar1;
  uint uVar2;
  ushort in_FPUControlWord;
  undefined4 local_c;
  
  local_c = 0;
  if (0 < DAT_10023b74) {
    local_c = MXCSR;
  }
  uVar1 = FUN_100167a7((uint)in_FPUControlWord);
  uVar2 = FUN_1001672a(local_c);
  return (uVar2 | uVar1) & 799;
}



uint FUN_10016a10(void)

{
  uint uVar1;
  uint uVar2;
  ushort in_FPUStatusWord;
  undefined4 local_c;
  
  uVar2 = 0;
  local_c = 0;
  if (0 < DAT_10023b74) {
    local_c = MXCSR;
  }
  uVar1 = 0;
  if ((in_FPUStatusWord & 0x3d) != 0) {
    if ((in_FPUStatusWord & 1) != 0) {
      uVar1 = 0x100010;
    }
    if ((in_FPUStatusWord & 4) != 0) {
      uVar1 = uVar1 | 0x80008;
    }
    if ((in_FPUStatusWord & 8) != 0) {
      uVar1 = uVar1 | 0x40004;
    }
    if ((in_FPUStatusWord & 0x10) != 0) {
      uVar1 = uVar1 | 0x20002;
    }
    if ((in_FPUStatusWord & 0x20) != 0) {
      uVar1 = uVar1 | 0x10001;
    }
  }
  if ((local_c & 0x3d) != 0) {
    if ((local_c & 1) != 0) {
      uVar2 = 0x10000010;
    }
    if ((local_c & 4) != 0) {
      uVar2 = uVar2 | 0x8000008;
    }
    if ((local_c & 8) != 0) {
      uVar2 = uVar2 | 0x4000004;
    }
    if ((local_c & 0x10) != 0) {
      uVar2 = uVar2 | 0x2000002;
    }
    if ((local_c & 0x20) != 0) {
      uVar2 = uVar2 | 0x1000001;
    }
  }
  return uVar1 | uVar2;
}



void __cdecl FUN_10016ab8(uint param_1)

{
  uint uVar1;
  uint uVar2;
  
  FUN_1001681a(799);
  FUN_1001681a(param_1);
  uVar1 = MXCSR;
  if (0 < DAT_10023b74) {
    uVar2 = FUN_1001688b(799);
    MXCSR = FUN_1001688b(param_1);
    MXCSR = ~uVar2 & uVar1 | MXCSR;
  }
  return;
}



void __cdecl FUN_10016b38(uint param_1)

{
  uint uVar1;
  byte bVar2;
  byte bVar3;
  undefined3 extraout_var;
  undefined3 extraout_var_00;
  
  FUN_1001696c(0x1f1f001f);
  FUN_1001696c(param_1);
  uVar1 = MXCSR;
  if (0 < DAT_10023b74) {
    bVar2 = FUN_1001690b(0x1f1f001f);
    bVar3 = FUN_1001690b(param_1);
    MXCSR = ~CONCAT31(extraout_var,bVar2) & uVar1 | CONCAT31(extraout_var_00,bVar3);
  }
  return;
}



uint FUN_10016bb8(void)

{
  uint uVar1;
  uint uVar2;
  ushort in_FPUStatusWord;
  
  if (DAT_10023b74 < 1) {
    uVar1 = 0;
    if ((in_FPUStatusWord & 0x3f) != 0) {
      if ((in_FPUStatusWord & 1) != 0) {
        uVar1 = 0x10;
      }
      if ((in_FPUStatusWord & 4) != 0) {
        uVar1 = uVar1 | 8;
      }
      if ((in_FPUStatusWord & 8) != 0) {
        uVar1 = uVar1 | 4;
      }
      if ((in_FPUStatusWord & 0x10) != 0) {
        uVar1 = uVar1 | 2;
      }
      if ((in_FPUStatusWord & 0x20) != 0) {
        uVar1 = uVar1 | 1;
      }
      if ((in_FPUStatusWord & 2) != 0) {
        uVar1 = uVar1 | 0x80000;
      }
    }
  }
  else {
    uVar1 = 0;
    uVar2 = 0;
    if ((in_FPUStatusWord & 0x3f) != 0) {
      if ((in_FPUStatusWord & 1) != 0) {
        uVar2 = 0x10;
      }
      if ((in_FPUStatusWord & 4) != 0) {
        uVar2 = uVar2 | 8;
      }
      if ((in_FPUStatusWord & 8) != 0) {
        uVar2 = uVar2 | 4;
      }
      if ((in_FPUStatusWord & 0x10) != 0) {
        uVar2 = uVar2 | 2;
      }
      if ((in_FPUStatusWord & 0x20) != 0) {
        uVar2 = uVar2 | 1;
      }
      if ((in_FPUStatusWord & 2) != 0) {
        uVar2 = uVar2 | 0x80000;
      }
    }
    if ((MXCSR & 0x3f) != 0) {
      if ((MXCSR & 1) != 0) {
        uVar1 = 0x10;
      }
      if ((MXCSR & 4) != 0) {
        uVar1 = uVar1 | 8;
      }
      if ((MXCSR & 8) != 0) {
        uVar1 = uVar1 | 4;
      }
      if ((MXCSR & 0x10) != 0) {
        uVar1 = uVar1 | 2;
      }
      if ((MXCSR & 0x20) != 0) {
        uVar1 = uVar1 | 1;
      }
      if ((MXCSR & 2) != 0) {
        uVar1 = uVar1 | 0x80000;
      }
    }
    uVar1 = uVar1 | uVar2;
    MXCSR = MXCSR & 0xffffffc0;
  }
  return uVar1;
}



void FUN_10016cb0(void)

{
  float10 in_ST0;
  
  FUN_10016cce((double)in_ST0);
  return;
}



float10 __cdecl FUN_10016cce(double param_1)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  ulonglong uVar6;
  double dVar7;
  undefined1 in_XMM0 [16];
  double dVar8;
  double dVar9;
  double dVar10;
  double dVar11;
  double local_c;
  
  iVar4 = 0;
  while( true ) {
    uVar6 = in_XMM0._0_8_;
    uVar2 = (uint)(ushort)(in_XMM0._6_2_ >> 4);
    dVar7 = (double)(uVar6 & 0xfffffffffffff | 0x3ff0000000000000);
    uVar1 = SUB82(dVar7 + 4398046511103.008,0) & 0x7f0;
    dVar9 = (double)(uVar6 & 0xfffff80000000 | 0x3ff0000000000000);
    dVar11 = (double)(uVar6 & 0xfffff80000000 | 0x3ff0000000000000);
    dVar10 = dVar9 * *(double *)(&DAT_1001ff70 + uVar1) - 0.43359375;
    dVar7 = (dVar7 - dVar9) * *(double *)(&DAT_1001ff70 + uVar1);
    dVar8 = ((double)(uVar6 & 0xfffffffffffff | 0x3ff0000000000000) - dVar11) *
            *(double *)(&UNK_1001ff78 + uVar1);
    dVar9 = dVar7 + dVar10;
    in_XMM0._8_8_ = dVar8 + (dVar11 * *(double *)(&UNK_1001ff78 + uVar1) - 0.43359375);
    uVar3 = uVar2 - 1;
    if (uVar3 < 0x7fe) {
      iVar4 = (uVar2 - 0x3ff) + iVar4;
      dVar11 = (double)iVar4;
      iVar5 = 0;
      if (uVar1 + iVar4 * 0x400 == 0) {
        iVar5 = 0x10;
      }
      return (float10)(((in_XMM0._8_8_ * -3.0717952561537047 + 1.775881635348345) * in_XMM0._8_8_ +
                       -1.155016766740187) * in_XMM0._8_8_ * in_XMM0._8_8_ +
                       ((dVar9 * 21.535473262846583 + -10.893557852776363) * dVar9 +
                       5.667600603343536) * dVar9 * dVar9 * dVar9 * dVar9 * dVar9 +
                       dVar9 * 0.0016161024074997105 +
                       *(double *)(&UNK_1001fb68 + uVar1) + dVar11 * 2.8363394551044964e-14 +
                       (double)((ulonglong)dVar8 & *(ulonglong *)(&UNK_1001f988 + iVar5)) +
                      *(double *)(&DAT_1001fb60 + uVar1) + dVar10 + dVar11 * 0.30102999566395283 +
                      (double)((ulonglong)dVar7 & *(ulonglong *)(&DAT_1001f980 + iVar5)));
    }
    local_c = (double)-(ulonglong)(param_1 == 0.0);
    if (SUB82(local_c,0) != 0) break;
    if (uVar3 != 0xffffffff) {
      if (uVar3 < 0x7ff) {
        local_c = 2.225073858507201e-308;
        if ((double)((ulonglong)param_1 & 0xfffffffffffff | 0x3ff0000000000000) == 1.0) {
          return (float10)INFINITY;
        }
        iVar4 = 0x3e9;
      }
      else if (((uVar2 & 0x7ff) < 0x7ff) ||
              (SUB84(param_1,0) == 0 && ((ulonglong)param_1 & 0xfffff00000000) == 0)) {
        local_c = -NAN;
        iVar4 = 9;
      }
      else {
        iVar4 = 0x3e9;
      }
      goto LAB_10016eda;
    }
    in_XMM0._0_8_ = param_1 * 4503599627370496.0;
    iVar4 = -0x34;
  }
  local_c = -INFINITY;
  iVar4 = 8;
LAB_10016eda:
  FUN_10017523(&param_1,&param_1,&local_c,iVar4);
  return (float10)local_c;
}



undefined4 FUN_1001736c(void)

{
  uint in_EAX;
  
  if ((in_EAX & 0x80000) != 0) {
    return 0;
  }
  return 0;
}



uint __fastcall FUN_10017385(undefined4 param_1,int param_2)

{
  uint uVar1;
  
  uVar1 = *(uint *)(param_2 + 4) & 0x7ff00000;
  if (uVar1 != 0x7ff00000) {
    return uVar1;
  }
  return *(uint *)(param_2 + 4);
}



uint __cdecl FUN_100173c8(undefined4 param_1,uint param_2)

{
  if ((param_2 & 0x7ff00000) != 0x7ff00000) {
    return param_2 & 0x7ff00000;
  }
  return param_2;
}



void __fastcall
FUN_100173eb(undefined4 param_1,int param_2,undefined4 param_3,undefined4 param_4,undefined4 param_5
            )

{
  ushort in_FPUStatusWord;
  ushort unaff_retaddr;
  
  if (((unaff_retaddr != 0x27f) && ((unaff_retaddr & 0x20) != 0)) &&
     ((in_FPUStatusWord & 0x20) != 0)) {
    FUN_100174e7(param_1,param_2,unaff_retaddr,param_3,param_4,param_5);
    return;
  }
  return;
}



float10 __fastcall
FUN_100174d0(undefined4 param_1,int param_2,undefined2 param_3,undefined4 param_4,undefined4 param_5
            ,undefined4 param_6,undefined4 param_7,undefined4 param_8)

{
  float10 in_ST0;
  int local_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 local_14;
  undefined4 local_10;
  double dStack_c;
  
  local_14 = param_7;
  local_10 = param_8;
  dStack_c = (double)in_ST0;
  uStack_1c = param_5;
  uStack_18 = param_6;
  uStack_20 = param_1;
  FUN_10017ce2(param_2,&local_24,&param_3);
  return (float10)dStack_c;
}



float10 __fastcall
FUN_100174e7(undefined4 param_1,int param_2,ushort param_3,undefined4 param_4,undefined4 param_5,
            undefined4 param_6)

{
  float10 in_ST0;
  int local_24;
  undefined4 local_20;
  undefined4 local_1c;
  undefined4 local_18;
  double local_c;
  
  local_c = (double)in_ST0;
  local_1c = param_5;
  local_18 = param_6;
  local_20 = param_1;
  FUN_10017ce2(param_2,&local_24,&param_3);
  return (float10)local_c;
}



void __cdecl FUN_10017523(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,int param_4)

{
  undefined8 uVar1;
  code *pcVar2;
  int iVar3;
  undefined4 *puVar4;
  undefined4 local_28;
  char *local_24;
  undefined8 local_20;
  undefined8 local_18;
  undefined8 local_10;
  uint local_8;
  
  local_8 = DAT_10023004 ^ (uint)&stack0xfffffffc;
  if (DAT_10024218 == 0) {
    pcVar2 = FUN_100126a0;
  }
  else {
    pcVar2 = (code *)DecodePointer(DAT_10024244);
  }
  if (0x1a < param_4) {
    if (param_4 != 0x1b) {
      if (param_4 == 0x1c) {
        local_24 = "pow";
      }
      else if (param_4 == 0x31) {
        local_24 = "sqrt";
      }
      else if (param_4 == 0x3a) {
        local_24 = "acos";
      }
      else {
        if (param_4 != 0x3d) {
          if ((param_4 != 1000) && (param_4 != 0x3e9)) goto LAB_1001772b;
          uVar1 = *param_1;
          goto LAB_10017678;
        }
        local_24 = "asin";
      }
      goto LAB_10017597;
    }
    local_28 = 2;
LAB_100176e9:
    local_24 = "pow";
    goto LAB_100176f0;
  }
  if (param_4 == 0x1a) {
    uVar1 = 0x3ff0000000000000;
LAB_10017678:
    *param_3 = uVar1;
    goto LAB_1001772b;
  }
  if (param_4 < 0xf) {
    if (param_4 == 0xe) {
      local_28 = 3;
      local_24 = "exp";
    }
    else {
      if (param_4 != 2) {
        if (param_4 == 3) {
          local_24 = "log";
        }
        else {
          if (param_4 == 8) {
            local_28 = 2;
            local_24 = "log10";
            goto LAB_100176f0;
          }
          if (param_4 != 9) goto LAB_1001772b;
          local_24 = "log10";
        }
LAB_10017597:
        local_28 = 1;
        local_20 = *param_1;
        local_18 = *param_2;
        puVar4 = &local_28;
        local_10 = *param_3;
        _guard_check_icall();
        iVar3 = (*pcVar2)(puVar4);
        if (iVar3 == 0) {
          puVar4 = FUN_1000f661();
          *puVar4 = 0x21;
        }
        goto LAB_10017726;
      }
      local_28 = 2;
      local_24 = "log";
    }
LAB_100176f0:
    local_20 = *param_1;
    local_18 = *param_2;
    puVar4 = &local_28;
    local_10 = *param_3;
    _guard_check_icall();
    iVar3 = (*pcVar2)(puVar4);
    if (iVar3 == 0) {
      puVar4 = FUN_1000f661();
      *puVar4 = 0x22;
    }
  }
  else {
    if (param_4 == 0xf) {
      local_24 = "exp";
    }
    else {
      if (param_4 == 0x18) {
        local_28 = 3;
        goto LAB_100176e9;
      }
      if (param_4 != 0x19) goto LAB_1001772b;
      local_24 = "pow";
    }
    local_28 = 4;
    local_20 = *param_1;
    local_18 = *param_2;
    puVar4 = &local_28;
    local_10 = *param_3;
    _guard_check_icall();
    (*pcVar2)(puVar4);
  }
LAB_10017726:
  *param_3 = local_10;
LAB_1001772b:
  FUN_1000ae71(local_8 ^ (uint)&stack0xfffffffc);
  return;
}



undefined2 __cdecl FUN_100177f4(undefined2 param_1)

{
  int iVar1;
  undefined1 local_8 [4];
  
  if (DAT_10023780 == -2) {
    FUN_1001862b();
  }
  if ((DAT_10023780 == -1) || (iVar1 = WriteConsoleW(DAT_10023780,&param_1,1,local_8,0), iVar1 == 0)
     ) {
    param_1 = 0xffff;
  }
  return param_1;
}



int FUN_10017aa1(void)

{
  short in_FPUStatusWord;
  
  return (int)in_FPUStatusWord;
}



int FUN_10017ab4(void)

{
  short in_FPUControlWord;
  
  return (int)in_FPUControlWord;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

void FUN_10017ae0(void)

{
  return;
}



int FUN_10017b3b(void)

{
  short in_FPUStatusWord;
  
  return (int)in_FPUStatusWord;
}



undefined4 __cdecl FUN_10017b4d(double param_1)

{
  uint uVar1;
  float10 fVar2;
  float10 fVar3;
  
  uVar1 = FUN_10018661(SUB84(param_1,0),(uint)((ulonglong)param_1 >> 0x20));
  if ((uVar1 & 0x90) == 0) {
    fVar2 = FUN_10017ded(param_1);
    if ((float10)param_1 == fVar2) {
      fVar2 = (float10)param_1 * (float10)0.5;
      fVar3 = FUN_10017ded((double)fVar2);
      if ((float10)(double)fVar2 == fVar3) {
        return 2;
      }
      return 1;
    }
  }
  return 0;
}



undefined4 __cdecl FUN_10017bb7(int param_1,int param_2,int param_3,int param_4,undefined8 *param_5)

{
  double dVar1;
  undefined8 uVar2;
  int iVar3;
  
  dVar1 = ABS((double)CONCAT44(param_2,param_1));
  if (param_4 == 0x7ff00000) {
    if (param_3 != 0) goto LAB_10017c4b;
    uVar2 = 0x3ff0000000000000;
    if (dVar1 <= 1.0) {
      if (dVar1 < 1.0) {
        uVar2 = 0;
      }
      goto LAB_10017cdc;
    }
  }
  else {
    if ((param_4 == -0x100000) && (param_3 == 0)) {
      if (dVar1 <= 1.0) {
        uVar2 = 0x3ff0000000000000;
        if (dVar1 < 1.0) {
          uVar2 = 0x7ff0000000000000;
        }
      }
      else {
        uVar2 = 0;
      }
      goto LAB_10017cdc;
    }
LAB_10017c4b:
    if (param_2 != 0x7ff00000) {
      if (param_2 != -0x100000) {
        return 0;
      }
      if (param_1 != 0) {
        return 0;
      }
      iVar3 = FUN_10017b4d((double)CONCAT44(param_4,param_3));
      uVar2 = 0;
      if ((double)CONCAT44(param_4,param_3) <= 0.0) {
        if (0.0 <= (double)CONCAT44(param_4,param_3)) {
          uVar2 = 0x3ff0000000000000;
        }
        else if (iVar3 == 1) {
          uVar2 = 0x8000000000000000;
        }
      }
      else {
        uVar2 = 0x7ff0000000000000;
        if (iVar3 == 1) {
          uVar2 = 0xfff0000000000000;
        }
      }
      goto LAB_10017cdc;
    }
    if (param_1 != 0) {
      return 0;
    }
    if ((double)CONCAT44(param_4,param_3) <= 0.0) {
      uVar2 = 0;
      if (0.0 <= (double)CONCAT44(param_4,param_3)) {
        uVar2 = 0x3ff0000000000000;
      }
      goto LAB_10017cdc;
    }
  }
  uVar2 = 0x7ff0000000000000;
LAB_10017cdc:
  *param_5 = uVar2;
  return 0;
}



void __cdecl FUN_10017ce2(int param_1,int *param_2,ushort *param_3)

{
  bool bVar1;
  undefined3 extraout_var;
  int iVar2;
  uint uVar3;
  uint local_94;
  uint local_90 [12];
  undefined8 local_60;
  uint local_50;
  uint local_14;
  
  local_14 = DAT_10023004 ^ (uint)&stack0xfffffff0;
  local_94 = (uint)*param_3;
  iVar2 = *param_2;
  if (iVar2 == 1) {
LAB_10017d4a:
    uVar3 = 8;
  }
  else if (iVar2 == 2) {
    uVar3 = 4;
  }
  else if (iVar2 == 3) {
    uVar3 = 0x11;
  }
  else if (iVar2 == 4) {
    uVar3 = 0x12;
  }
  else {
    if (iVar2 == 5) goto LAB_10017d4a;
    if (iVar2 != 8) goto LAB_10017dac;
    uVar3 = 0x10;
  }
  bVar1 = FUN_10017f05(uVar3,(double *)(param_2 + 6),local_94);
  if (CONCAT31(extraout_var,bVar1) == 0) {
    if (((param_1 == 0x10) || (param_1 == 0x16)) || (param_1 == 0x1d)) {
      local_60 = *(undefined8 *)(param_2 + 4);
      local_50 = local_50 & 0xffffffe3 | 3;
    }
    else {
      local_50 = local_50 & 0xfffffffe;
    }
    FUN_100180e5(local_90,&local_94,uVar3,param_1,(uint *)(param_2 + 2),(uint *)(param_2 + 6));
  }
LAB_10017dac:
  FUN_10017ab4();
  if (((*param_2 == 8) || (bVar1 = FUN_10012673(), !bVar1)) ||
     (iVar2 = FUN_100126a0(param_2), iVar2 == 0)) {
    FUN_100183f9(*param_2);
  }
  FUN_1000ae71(local_14 ^ (uint)&stack0xfffffff0);
  return;
}



float10 __cdecl FUN_10017ded(double param_1)

{
  return (float10)ROUND(param_1);
}



int __cdecl FUN_10017e03(uint param_1)

{
  undefined4 uStack_8;
  
  if ((param_1 & 0x20) == 0) {
    if ((param_1 & 8) != 0) {
      return 1;
    }
    if ((param_1 & 4) == 0) {
      if ((param_1 & 1) == 0) {
        return (param_1 & 2) * 2;
      }
      uStack_8 = 3;
    }
    else {
      uStack_8 = 2;
    }
  }
  else {
    uStack_8 = 5;
  }
  return uStack_8;
}



void __cdecl FUN_10017e37(uint param_1,int param_2,undefined8 param_3,double param_4,uint param_5)

{
  bool bVar1;
  undefined3 extraout_var;
  int iVar2;
  uint local_90 [16];
  uint local_50;
  uint local_14;
  
  local_14 = DAT_10023004 ^ (uint)&stack0xfffffff0;
  bVar1 = FUN_10017f05(param_1,&param_4,param_5);
  if (CONCAT31(extraout_var,bVar1) == 0) {
    local_50 = local_50 & 0xfffffffe;
    FUN_10018108(local_90,&param_5,param_1,param_2,(uint *)&param_3,(uint *)&param_4,0);
  }
  iVar2 = FUN_10017e03(param_1);
  bVar1 = FUN_10012673();
  if ((bVar1) && (iVar2 != 0)) {
    FUN_10018428(iVar2,param_2,(int)param_3,(int)((ulonglong)param_3 >> 0x20),0,0,SUB84(param_4,0),
                 (int)((ulonglong)param_4 >> 0x20));
  }
  else {
    FUN_100183f9(iVar2);
    FUN_10017ab4();
  }
  FUN_1000ae71(local_14 ^ (uint)&stack0xfffffff0);
  return;
}



bool __cdecl FUN_10017f05(uint param_1,double *param_2,uint param_3)

{
  double dVar1;
  int iVar2;
  uint uVar3;
  bool bVar4;
  float10 fVar5;
  float10 fVar6;
  uint local_14;
  byte bStack_10;
  undefined1 uStack_f;
  ushort uStack_e;
  int local_8;
  
  uVar3 = param_1 & 0x1f;
  if (((param_1 & 8) != 0) && ((param_3 & 1) != 0)) {
    FUN_10017ae0();
    uVar3 = param_1 & 0x17;
    goto LAB_100180c2;
  }
  if ((param_1 & param_3 & 4) != 0) {
    FUN_10017ae0();
    uVar3 = param_1 & 0x1b;
    goto LAB_100180c2;
  }
  if (((param_1 & 1) == 0) || ((param_3 & 8) == 0)) {
    if (((param_1 & 2) != 0) && ((param_3 & 0x10) != 0)) {
      bVar4 = (param_1 & 0x10) != 0;
      if (*param_2 == 0.0) {
        bVar4 = true;
      }
      else {
        fVar5 = (float10)FUN_100184ca(SUB84(*param_2,0),(uint)((ulonglong)*param_2 >> 0x20),&local_8
                                     );
        local_8 = local_8 + -0x600;
        dVar1 = (double)fVar5;
        local_14 = SUB84(dVar1,0);
        bStack_10 = (byte)((ulonglong)dVar1 >> 0x20);
        uStack_f = (undefined1)((ulonglong)dVar1 >> 0x28);
        uStack_e = (ushort)((ulonglong)dVar1 >> 0x30);
        if (local_8 < -0x432) {
          fVar6 = (float10)0 * fVar5;
          bVar4 = true;
        }
        else {
          uStack_e = uStack_e & 0xf | 0x10;
          if (local_8 < -0x3fd) {
            iVar2 = -0x3fd - local_8;
            do {
              if (((local_14 & 1) != 0) && (!bVar4)) {
                bVar4 = true;
              }
              local_14 = local_14 >> 1;
              if ((bStack_10 & 1) != 0) {
                local_14 = local_14 | 0x80000000;
              }
              uVar3 = CONCAT22(uStack_e,CONCAT11(uStack_f,bStack_10)) >> 1;
              bStack_10 = (byte)uVar3;
              uStack_f = (undefined1)(uVar3 >> 8);
              uStack_e = uStack_e >> 1;
              iVar2 = iVar2 + -1;
            } while (iVar2 != 0);
          }
          fVar6 = (float10)(double)CONCAT26(uStack_e,CONCAT15(uStack_f,CONCAT14(bStack_10,local_14))
                                           );
          if (fVar5 < (float10)0) {
            fVar6 = -fVar6;
          }
        }
        *param_2 = (double)fVar6;
      }
      if (bVar4) {
        FUN_10017ae0();
      }
      uVar3 = param_1 & 0x1d;
    }
    goto LAB_100180c2;
  }
  FUN_10017ae0();
  uVar3 = param_3 & 0xc00;
  if (uVar3 == 0) {
    if (*param_2 <= 0.0) {
LAB_10017fdc:
      dVar1 = INFINITY;
      goto LAB_10017fe2;
    }
LAB_10017fd4:
    dVar1 = INFINITY;
LAB_10017fe4:
    *param_2 = dVar1;
  }
  else {
    if (uVar3 == 0x400) {
      if (*param_2 <= 0.0) goto LAB_10017fdc;
      dVar1 = 1.79769313486232e+308;
      goto LAB_10017fe4;
    }
    if (uVar3 == 0x800) {
      if (0.0 < *param_2) goto LAB_10017fd4;
      dVar1 = 1.79769313486232e+308;
LAB_10017fe2:
      dVar1 = -dVar1;
      goto LAB_10017fe4;
    }
    if (uVar3 == 0xc00) {
      dVar1 = 1.79769313486232e+308;
      if (0.0 < *param_2) goto LAB_10017fe4;
      goto LAB_10017fe2;
    }
  }
  uVar3 = param_1 & 0x1e;
LAB_100180c2:
  if (((param_1 & 0x10) != 0) && ((param_3 & 0x20) != 0)) {
    FUN_10017ae0();
    uVar3 = uVar3 & 0xffffffef;
  }
  return uVar3 == 0;
}



void __cdecl
FUN_100180e5(uint *param_1,uint *param_2,uint param_3,int param_4,uint *param_5,uint *param_6)

{
  FUN_10018108(param_1,param_2,param_3,param_4,param_5,param_6,0);
  return;
}



void __cdecl
FUN_10018108(uint *param_1,uint *param_2,uint param_3,int param_4,uint *param_5,uint *param_6,
            int param_7)

{
  uint *puVar1;
  uint *puVar2;
  uint uVar3;
  undefined4 uVar4;
  
  puVar1 = param_2;
  param_1[1] = 0;
  uVar4 = 0xc000000d;
  param_1[2] = 0;
  param_1[3] = 0;
  if ((param_3 & 0x10) != 0) {
    uVar4 = 0xc000008f;
    param_1[1] = param_1[1] | 1;
  }
  if ((param_3 & 2) != 0) {
    uVar4 = 0xc0000093;
    param_1[1] = param_1[1] | 2;
  }
  if ((param_3 & 1) != 0) {
    uVar4 = 0xc0000091;
    param_1[1] = param_1[1] | 4;
  }
  if ((param_3 & 4) != 0) {
    uVar4 = 0xc000008e;
    param_1[1] = param_1[1] | 8;
  }
  if ((param_3 & 8) != 0) {
    uVar4 = 0xc0000090;
    param_1[1] = param_1[1] | 0x10;
  }
  param_1[2] = param_1[2] ^ (~(*param_2 << 4) ^ param_1[2]) & 0x10;
  param_1[2] = param_1[2] ^ (~(*param_2 * 2) ^ param_1[2]) & 8;
  param_1[2] = param_1[2] ^ (~(*param_2 >> 1) ^ param_1[2]) & 4;
  param_1[2] = param_1[2] ^ (~(*param_2 >> 3) ^ param_1[2]) & 2;
  param_1[2] = param_1[2] ^ (~(*param_2 >> 5) ^ param_1[2]) & 1;
  uVar3 = FUN_10017b3b();
  puVar2 = param_6;
  if ((uVar3 & 1) != 0) {
    param_1[3] = param_1[3] | 0x10;
  }
  if ((uVar3 & 4) != 0) {
    param_1[3] = param_1[3] | 8;
  }
  if ((uVar3 & 8) != 0) {
    param_1[3] = param_1[3] | 4;
  }
  if ((uVar3 & 0x10) != 0) {
    param_1[3] = param_1[3] | 2;
  }
  if ((uVar3 & 0x20) != 0) {
    param_1[3] = param_1[3] | 1;
  }
  uVar3 = *puVar1 & 0xc00;
  if (uVar3 == 0) {
    *param_1 = *param_1 & 0xfffffffc;
  }
  else {
    if (uVar3 == 0x400) {
      uVar3 = *param_1 & 0xfffffffd | 1;
    }
    else {
      if (uVar3 != 0x800) {
        if (uVar3 == 0xc00) {
          *param_1 = *param_1 | 3;
        }
        goto LAB_1001826a;
      }
      uVar3 = *param_1 & 0xfffffffe | 2;
    }
    *param_1 = uVar3;
  }
LAB_1001826a:
  uVar3 = *puVar1 & 0x300;
  if (uVar3 == 0) {
    uVar3 = *param_1 & 0xffffffeb | 8;
LAB_100182a0:
    *param_1 = uVar3;
  }
  else {
    if (uVar3 == 0x200) {
      uVar3 = *param_1 & 0xffffffe7 | 4;
      goto LAB_100182a0;
    }
    if (uVar3 == 0x300) {
      *param_1 = *param_1 & 0xffffffe3;
    }
  }
  *param_1 = *param_1 ^ (param_4 << 5 ^ *param_1) & 0x1ffe0;
  param_1[8] = param_1[8] | 1;
  if (param_7 == 0) {
    param_1[8] = param_1[8] & 0xffffffe3 | 2;
    *(undefined8 *)(param_1 + 4) = *(undefined8 *)param_5;
    param_1[0x18] = param_1[0x18] | 1;
    param_1[0x18] = param_1[0x18] & 0xffffffe3 | 2;
    *(undefined8 *)(param_1 + 0x14) = *(undefined8 *)param_6;
  }
  else {
    param_1[8] = param_1[8] & 0xffffffe1;
    param_1[4] = *param_5;
    param_1[0x18] = param_1[0x18] | 1;
    param_1[0x18] = param_1[0x18] & 0xffffffe1;
    param_1[0x14] = *param_6;
  }
  FUN_10017aa1();
  RaiseException(uVar4,0,1,&param_1);
  if ((param_1[2] & 0x10) != 0) {
    *puVar1 = *puVar1 & 0xfffffffe;
  }
  if ((param_1[2] & 8) != 0) {
    *puVar1 = *puVar1 & 0xfffffffb;
  }
  if ((param_1[2] & 4) != 0) {
    *puVar1 = *puVar1 & 0xfffffff7;
  }
  if ((param_1[2] & 2) != 0) {
    *puVar1 = *puVar1 & 0xffffffef;
  }
  if ((param_1[2] & 1) != 0) {
    *puVar1 = *puVar1 & 0xffffffdf;
  }
  uVar3 = *param_1 & 3;
  if (uVar3 == 0) {
    *puVar1 = *puVar1 & 0xfffff3ff;
  }
  else {
    if (uVar3 == 1) {
      uVar3 = *puVar1 & 0xfffff7ff | 0x400;
    }
    else {
      if (uVar3 != 2) {
        if (uVar3 == 3) {
          *puVar1 = *puVar1 | 0xc00;
        }
        goto LAB_100183b1;
      }
      uVar3 = *puVar1 & 0xfffffbff | 0x800;
    }
    *puVar1 = uVar3;
  }
LAB_100183b1:
  uVar3 = *param_1 >> 2 & 7;
  if (uVar3 == 0) {
    uVar3 = *puVar1 & 0xfffff3ff | 0x300;
  }
  else {
    if (uVar3 != 1) {
      if (uVar3 == 2) {
        *puVar1 = *puVar1 & 0xfffff3ff;
      }
      goto LAB_100183e2;
    }
    uVar3 = *puVar1 & 0xfffff3ff | 0x200;
  }
  *puVar1 = uVar3;
LAB_100183e2:
  if (param_7 == 0) {
    *(undefined8 *)puVar2 = *(undefined8 *)(param_1 + 0x14);
  }
  else {
    *puVar2 = param_1[0x14];
  }
  return;
}



void __cdecl FUN_100183f9(int param_1)

{
  undefined4 *puVar1;
  
  if (param_1 == 1) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x21;
  }
  else if (param_1 - 2U < 2) {
    puVar1 = FUN_1000f661();
    *puVar1 = 0x22;
    return;
  }
  return;
}



float10 __cdecl
FUN_10018428(int param_1,int param_2,undefined4 param_3,undefined4 param_4,undefined4 param_5,
            undefined4 param_6,undefined4 param_7,undefined4 param_8)

{
  double dVar1;
  int iVar2;
  int local_24;
  int local_20;
  undefined4 local_1c;
  undefined4 local_18;
  undefined4 local_14;
  undefined4 local_10;
  undefined4 local_c;
  undefined4 uStack_8;
  
  local_20 = 0;
  iVar2 = 0;
  do {
    if ((&DAT_10020410)[iVar2 * 2] == param_2) {
      local_20 = *(int *)(&UNK_10020414 + iVar2 * 8);
      break;
    }
    iVar2 = iVar2 + 1;
  } while (iVar2 < 0x1d);
  if (local_20 == 0) {
    FUN_10017ab4();
    FUN_100183f9(param_1);
    dVar1 = (double)CONCAT44(param_8,param_7);
  }
  else {
    local_1c = param_3;
    local_18 = param_4;
    local_14 = param_5;
    local_10 = param_6;
    local_c = param_7;
    local_24 = param_1;
    uStack_8 = param_8;
    FUN_10017ab4();
    iVar2 = FUN_100126a0(&local_24);
    if (iVar2 == 0) {
      FUN_100183f9(param_1);
    }
    dVar1 = (double)CONCAT44(uStack_8,local_c);
  }
  return (float10)dVar1;
}



void __cdecl FUN_100184ca(int param_1,uint param_2,int *param_3)

{
  uint uVar1;
  double dVar2;
  uint uVar3;
  ushort uVar4;
  int iVar5;
  
  dVar2 = (double)CONCAT17(param_2._3_1_,
                           CONCAT16(param_2._2_1_,CONCAT24((undefined2)param_2,param_1)));
  if (dVar2 == 0.0) {
    iVar5 = 0;
  }
  else if (((param_2 & 0x7ff00000) == 0) && (((param_2 & 0xfffff) != 0 || (param_1 != 0)))) {
    iVar5 = -0x3fd;
    uVar3 = param_2;
    if ((param_2 & 0x100000) == 0) {
      do {
        uVar1 = uVar3 * 2;
        param_2._0_2_ = (undefined2)uVar1;
        uVar3 = uVar1;
        if (param_1 < 0) {
          uVar3 = uVar1 | 1;
          param_2._0_2_ = (undefined2)uVar3;
        }
        param_1 = param_1 * 2;
        iVar5 = iVar5 + -1;
      } while ((uVar1 & 0x100000) == 0);
      param_2 = CONCAT22((short)(uVar1 >> 0x10),(undefined2)param_2);
    }
    uVar4 = (ushort)(param_2 >> 0x10) & 0xffef;
    param_2._2_1_ = (undefined1)uVar4;
    param_2._3_1_ = (byte)(uVar4 >> 8);
    if (dVar2 < 0.0) {
      param_2._3_1_ = param_2._3_1_ | 0x80;
    }
    FUN_1001859e(CONCAT17(param_2._3_1_,
                          CONCAT16(param_2._2_1_,CONCAT24((undefined2)param_2,param_1))),0);
  }
  else {
    FUN_1001859e(dVar2,0);
    iVar5 = (param_2 >> 0x14 & 0x7ff) - 0x3fe;
  }
  *param_3 = iVar5;
  return;
}



float10 __cdecl FUN_1001859e(undefined8 param_1,short param_2)

{
  undefined8 local_c;
  
  local_c = (double)CONCAT26((param_2 + 0x3fe) * 0x10 | param_1._6_2_ & 0x800f,(int6)param_1);
  return (float10)local_c;
}



undefined4 __cdecl FUN_100185cd(int param_1,uint param_2)

{
  undefined4 uStack_8;
  
  if (param_2 == 0x7ff00000) {
    if (param_1 == 0) {
      return 1;
    }
  }
  else if ((param_2 == 0xfff00000) && (param_1 == 0)) {
    return 2;
  }
  if ((param_2._2_2_ & 0x7ff8) == 0x7ff8) {
    uStack_8 = 3;
  }
  else {
    if (((param_2._2_2_ & 0x7ff8) != 0x7ff0) || (((param_2 & 0x7ffff) == 0 && (param_1 == 0)))) {
      return 0;
    }
    uStack_8 = 4;
  }
  return uStack_8;
}



void FUN_1001862b(void)

{
  DAT_10023780 = CreateFileW(L"CONOUT$",0x40000000,3,0,3,0,0);
  return;
}



int __cdecl FUN_10018661(int param_1,uint param_2)

{
  int iVar1;
  
  if ((param_2._2_2_ & 0x7ff0) == 0x7ff0) {
    iVar1 = FUN_100185cd(param_1,(uint)(CONCAT26(param_2._2_2_,CONCAT24((undefined2)param_2,param_1)
                                                ) >> 0x20));
    if (iVar1 == 1) {
      return 0x200;
    }
    if (iVar1 == 2) {
      iVar1 = 4;
    }
    else {
      if (iVar1 != 3) {
        return 1;
      }
      iVar1 = 2;
    }
    return iVar1;
  }
  if (((param_2 & 0x7ff00000) == 0) && (((param_2 & 0xfffff) != 0 || (param_1 != 0)))) {
    return (-(uint)((param_2 & 0x80000000) != 0) & 0xffffff90) + 0x80;
  }
  if ((double)CONCAT26(param_2._2_2_,CONCAT24((undefined2)param_2,param_1)) == 0.0) {
    return (-(uint)((param_2 & 0x80000000) != 0) & 0xffffffe0) + 0x40;
  }
  return (-(uint)((param_2 & 0x80000000) != 0) & 0xffffff08) + 0x100;
}



void IsProcessorFeaturePresent(void)

{
                    // WARNING: Could not recover jumptable at 0x10018706. Too many branches
                    // WARNING: Treating indirect jump as call
  IsProcessorFeaturePresent();
  return;
}



void RtlUnwind(void)

{
                    // WARNING: Could not recover jumptable at 0x1001870c. Too many branches
                    // WARNING: Treating indirect jump as call
  RtlUnwind();
  return;
}



int __cdecl FUN_10018720(int param_1,uint param_2)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  
  uVar3 = 0;
  iVar2 = *(int *)(param_1 + 0x3c) + param_1;
  iVar1 = *(ushort *)(iVar2 + 0x14) + 0x18 + iVar2;
  if (*(ushort *)(iVar2 + 6) != 0) {
    do {
      if ((*(uint *)(iVar1 + 0xc) <= param_2) &&
         (param_2 < *(int *)(iVar1 + 8) + *(uint *)(iVar1 + 0xc))) {
        return iVar1;
      }
      uVar3 = uVar3 + 1;
      iVar1 = iVar1 + 0x28;
    } while (uVar3 < *(ushort *)(iVar2 + 6));
  }
  return 0;
}



uint __cdecl FUN_10018770(int param_1)

{
  uint uVar1;
  bool bVar2;
  undefined3 extraout_var;
  int iVar3;
  int *unaff_FS_OFFSET;
  int local_14;
  code *pcStack_10;
  uint local_c;
  undefined4 local_8;
  
  pcStack_10 = FUN_1000be10;
  local_14 = *unaff_FS_OFFSET;
  local_c = DAT_10023004 ^ 0x10022090;
  *unaff_FS_OFFSET = (int)&local_14;
  local_8 = 0;
  bVar2 = FUN_10018830((short *)&IMAGE_DOS_HEADER_10000000);
  if (CONCAT31(extraout_var,bVar2) != 0) {
    iVar3 = FUN_10018720(0x10000000,param_1 + 0xf0000000);
    if (iVar3 != 0) {
      uVar1 = *(uint *)(iVar3 + 0x24);
      *unaff_FS_OFFSET = local_14;
      return ~(uVar1 >> 0x1f) & 1;
    }
  }
  *unaff_FS_OFFSET = local_14;
  return 0;
}



bool __cdecl FUN_10018830(short *param_1)

{
  bool bVar1;
  
  if (*param_1 != 0x5a4d) {
    return false;
  }
  bVar1 = false;
  if (*(int *)(*(int *)(param_1 + 0x1e) + (int)param_1) == 0x4550) {
    bVar1 = (short)((int *)(*(int *)(param_1 + 0x1e) + (int)param_1))[6] == 0x10b;
  }
  return bVar1;
}



undefined8 FUN_10018870(uint param_1,uint param_2,uint param_3,uint param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  uint uVar9;
  
  uVar3 = param_1;
  uVar8 = param_4;
  uVar6 = param_2;
  uVar9 = param_3;
  if (param_4 == 0) {
    uVar3 = param_2 / param_3;
    iVar4 = (int)(((ulonglong)param_2 % (ulonglong)param_3 << 0x20 | (ulonglong)param_1) /
                 (ulonglong)param_3);
  }
  else {
    do {
      uVar5 = uVar8 >> 1;
      uVar9 = uVar9 >> 1 | (uint)((uVar8 & 1) != 0) << 0x1f;
      uVar7 = uVar6 >> 1;
      uVar3 = uVar3 >> 1 | (uint)((uVar6 & 1) != 0) << 0x1f;
      uVar8 = uVar5;
      uVar6 = uVar7;
    } while (uVar5 != 0);
    uVar1 = CONCAT44(uVar7,uVar3) / (ulonglong)uVar9;
    iVar4 = (int)uVar1;
    lVar2 = (ulonglong)param_3 * (uVar1 & 0xffffffff);
    uVar3 = (uint)((ulonglong)lVar2 >> 0x20);
    uVar8 = uVar3 + iVar4 * param_4;
    if (((CARRY4(uVar3,iVar4 * param_4)) || (param_2 < uVar8)) ||
       ((param_2 <= uVar8 && (param_1 < (uint)lVar2)))) {
      iVar4 = iVar4 + -1;
    }
    uVar3 = 0;
  }
  return CONCAT44(uVar3,iVar4);
}



// WARNING: Unable to track spacebase fully for stack
// WARNING: Variable defined which should be unmapped: param_2

void __cdecl FUN_10018910(undefined4 param_1,int param_2)

{
  int iVar1;
  undefined4 unaff_EBX;
  undefined4 unaff_ESI;
  undefined4 unaff_EDI;
  int *unaff_FS_OFFSET;
  undefined4 unaff_retaddr;
  uint auStack_1c [5];
  undefined1 local_8 [8];
  
  iVar1 = -param_2;
  *(undefined4 *)((int)auStack_1c + iVar1 + 0x10) = unaff_EBX;
  *(undefined4 *)((int)auStack_1c + iVar1 + 0xc) = unaff_ESI;
  *(undefined4 *)((int)auStack_1c + iVar1 + 8) = unaff_EDI;
  *(uint *)((int)auStack_1c + iVar1 + 4) = DAT_10023004 ^ (uint)&param_2;
  *(undefined4 *)((int)auStack_1c + iVar1) = unaff_retaddr;
  *unaff_FS_OFFSET = (int)local_8;
  return;
}



void FUN_10018959(void)

{
  uint unaff_EBP;
  
  FUN_1000ae71(*(uint *)(unaff_EBP - 0x1c) ^ unaff_EBP);
  FUN_1000b926();
  return;
}



longlong FUN_10018970(uint param_1,int param_2,uint param_3,int param_4)

{
  if (param_4 == 0 && param_2 == 0) {
    return (ulonglong)param_1 * (ulonglong)param_3;
  }
  return CONCAT44((int)((ulonglong)param_1 * (ulonglong)param_3 >> 0x20) +
                  param_2 * param_3 + param_1 * param_4,
                  (int)((ulonglong)param_1 * (ulonglong)param_3));
}



undefined8 FUN_100189b0(uint param_1,uint param_2,uint param_3,uint param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  bool bVar10;
  char cVar11;
  uint uVar9;
  
  cVar11 = (int)param_2 < 0;
  if ((bool)cVar11) {
    bVar10 = param_1 != 0;
    param_1 = -param_1;
    param_2 = -(uint)bVar10 - param_2;
  }
  if ((int)param_4 < 0) {
    cVar11 = cVar11 + '\x01';
    bVar10 = param_3 != 0;
    param_3 = -param_3;
    param_4 = -(uint)bVar10 - param_4;
  }
  uVar3 = param_1;
  uVar5 = param_3;
  uVar6 = param_2;
  uVar9 = param_4;
  if (param_4 == 0) {
    uVar3 = param_2 / param_3;
    iVar4 = (int)(((ulonglong)param_2 % (ulonglong)param_3 << 0x20 | (ulonglong)param_1) /
                 (ulonglong)param_3);
  }
  else {
    do {
      uVar8 = uVar9 >> 1;
      uVar5 = uVar5 >> 1 | (uint)((uVar9 & 1) != 0) << 0x1f;
      uVar7 = uVar6 >> 1;
      uVar3 = uVar3 >> 1 | (uint)((uVar6 & 1) != 0) << 0x1f;
      uVar6 = uVar7;
      uVar9 = uVar8;
    } while (uVar8 != 0);
    uVar1 = CONCAT44(uVar7,uVar3) / (ulonglong)uVar5;
    iVar4 = (int)uVar1;
    lVar2 = (ulonglong)param_3 * (uVar1 & 0xffffffff);
    uVar3 = (uint)((ulonglong)lVar2 >> 0x20);
    uVar5 = uVar3 + iVar4 * param_4;
    if (((CARRY4(uVar3,iVar4 * param_4)) || (param_2 < uVar5)) ||
       ((param_2 <= uVar5 && (param_1 < (uint)lVar2)))) {
      iVar4 = iVar4 + -1;
    }
    uVar3 = 0;
  }
  if (cVar11 == '\x01') {
    bVar10 = iVar4 != 0;
    iVar4 = -iVar4;
    uVar3 = -(uint)bVar10 - uVar3;
  }
  return CONCAT44(uVar3,iVar4);
}



ulonglong __fastcall FUN_10018a90(byte param_1,uint param_2)

{
  uint in_EAX;
  
  if (0x3f < param_1) {
    return 0;
  }
  if (param_1 < 0x20) {
    return CONCAT44(param_2 >> (param_1 & 0x1f),
                    in_EAX >> (param_1 & 0x1f) | param_2 << 0x20 - (param_1 & 0x1f));
  }
  return (ulonglong)(param_2 >> (param_1 & 0x1f));
}



// WARNING: This is an inlined function

void __alloca_probe_16(void)

{
  FUN_10018bc0();
  return;
}



// WARNING: This is an inlined function

void __alloca_probe_8(void)

{
  FUN_10018bc0();
  return;
}



longlong __fastcall FUN_10018ae0(byte param_1,int param_2)

{
  uint in_EAX;
  
  if (0x3f < param_1) {
    return 0;
  }
  if (param_1 < 0x20) {
    return CONCAT44(param_2 << (param_1 & 0x1f) | in_EAX >> 0x20 - (param_1 & 0x1f),
                    in_EAX << (param_1 & 0x1f));
  }
  return (ulonglong)(in_EAX << (param_1 & 0x1f)) << 0x20;
}



ulonglong __fastcall FUN_10018b00(undefined4 param_1,undefined4 param_2)

{
  ulonglong uVar1;
  uint uVar2;
  float fVar3;
  float10 in_ST0;
  uint local_20;
  float fStack_1c;
  
  if (DAT_10023b74 == 0) {
    uVar1 = (ulonglong)ROUND(in_ST0);
    local_20 = (uint)uVar1;
    fStack_1c = (float)(uVar1 >> 0x20);
    fVar3 = (float)in_ST0;
    if ((local_20 != 0) || (fVar3 = fStack_1c, (uVar1 & 0x7fffffff00000000) != 0)) {
      if ((int)fVar3 < 0) {
        uVar1 = uVar1 + (0x80000000 < (uint)-(float)(in_ST0 - (float10)(longlong)uVar1));
      }
      else {
        uVar2 = (uint)(0x80000000 < (uint)(float)(in_ST0 - (float10)(longlong)uVar1));
        uVar1 = CONCAT44((int)fStack_1c - (uint)(local_20 < uVar2),local_20 - uVar2);
      }
    }
    return uVar1;
  }
  return CONCAT44(param_2,(int)in_ST0);
}



void FUN_10018bc0(void)

{
  undefined1 *in_EAX;
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined4 unaff_retaddr;
  undefined1 auStack_4 [4];
  
  puVar2 = (undefined4 *)((int)&stack0x00000000 - (int)in_EAX & ~-(uint)(&stack0x00000000 < in_EAX))
  ;
  for (puVar1 = (undefined4 *)((uint)auStack_4 & 0xfffff000); puVar2 < puVar1;
      puVar1 = puVar1 + -0x400) {
  }
  *puVar2 = unaff_retaddr;
  return;
}



ulonglong __cdecl FUN_10018bf0(uint *param_1,uint *param_2,uint param_3)

{
  undefined8 uVar1;
  uint uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  undefined4 uVar12;
  undefined4 uVar13;
  undefined4 uVar14;
  undefined4 uVar15;
  undefined4 uVar16;
  undefined4 uVar17;
  undefined4 uVar18;
  undefined4 uVar19;
  undefined4 uVar20;
  undefined4 uVar21;
  undefined4 uVar22;
  undefined4 uVar23;
  undefined4 uVar24;
  undefined4 uVar25;
  undefined4 uVar26;
  undefined4 uVar27;
  undefined4 uVar28;
  undefined4 uVar29;
  undefined4 uVar30;
  undefined4 uVar31;
  undefined4 uVar32;
  undefined4 uVar33;
  uint uVar34;
  uint uVar35;
  uint uVar36;
  uint uVar37;
  uint uVar38;
  uint uVar39;
  uint uVar40;
  uint uVar41;
  uint uVar42;
  uint uVar43;
  uint uVar44;
  uint uVar45;
  uint uVar46;
  uint uVar47;
  uint uVar48;
  uint *puVar49;
  undefined4 *puVar50;
  undefined4 *puVar51;
  undefined4 *puVar52;
  undefined4 *puVar53;
  uint *puVar54;
  uint uVar55;
  ulonglong uVar56;
  
  if ((param_2 < param_1) && (param_1 < (uint *)(param_3 + (int)param_2))) {
    puVar50 = (undefined4 *)(param_3 + (int)param_2);
    puVar52 = (undefined4 *)(param_3 + (int)param_1);
    uVar47 = param_3;
    uVar48 = param_3;
    if (0x1f < param_3) {
      if ((DAT_10023010 >> 1 & 1) == 0) {
        if (((uint)puVar52 & 3) != 0) {
          uVar47 = (uint)puVar52 & 3;
          param_3 = param_3 - uVar47;
          do {
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            puVar50 = (undefined4 *)((int)puVar50 + -1);
            puVar52 = (undefined4 *)((int)puVar52 - 1);
            uVar47 = uVar47 - 1;
            uVar48 = 0;
          } while (uVar47 != 0);
        }
        uVar47 = param_3;
        if (0x1f < param_3) {
          uVar47 = param_3 >> 2;
          while( true ) {
            if (uVar47 == 0) break;
            uVar47 = uVar47 - 1;
            puVar52[-1] = puVar50[-1];
            puVar50 = puVar50 + -1;
            puVar52 = puVar52 + -1;
          }
          switch(param_3 & 3) {
          case 0:
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 1:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 2:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            *(undefined1 *)((int)puVar52 - 2) = *(undefined1 *)((int)puVar50 + -2);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 3:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            *(undefined1 *)((int)puVar52 - 2) = *(undefined1 *)((int)puVar50 + -2);
            *(undefined1 *)((int)puVar52 - 3) = *(undefined1 *)((int)puVar50 + -3);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          }
        }
      }
      else {
        while (puVar51 = puVar50, puVar53 = puVar52, ((uint)puVar52 & 0xf) != 0) {
          puVar50 = (undefined4 *)((int)puVar50 + -1);
          puVar52 = (undefined4 *)((int)puVar52 + -1);
          *(undefined1 *)puVar52 = *(undefined1 *)puVar50;
          uVar47 = uVar47 - 1;
        }
        do {
          puVar50 = puVar51;
          puVar52 = puVar53;
          if (uVar47 < 0x80) break;
          puVar50 = puVar51 + -0x20;
          puVar52 = puVar53 + -0x20;
          uVar3 = puVar51[-0x1f];
          uVar4 = puVar51[-0x1e];
          uVar5 = puVar51[-0x1d];
          uVar6 = puVar51[-0x1c];
          uVar7 = puVar51[-0x1b];
          uVar8 = puVar51[-0x1a];
          uVar9 = puVar51[-0x19];
          uVar10 = puVar51[-0x18];
          uVar11 = puVar51[-0x17];
          uVar12 = puVar51[-0x16];
          uVar13 = puVar51[-0x15];
          uVar14 = puVar51[-0x14];
          uVar15 = puVar51[-0x13];
          uVar16 = puVar51[-0x12];
          uVar17 = puVar51[-0x11];
          uVar18 = puVar51[-0x10];
          uVar19 = puVar51[-0xf];
          uVar20 = puVar51[-0xe];
          uVar21 = puVar51[-0xd];
          uVar22 = puVar51[-0xc];
          uVar23 = puVar51[-0xb];
          uVar24 = puVar51[-10];
          uVar25 = puVar51[-9];
          uVar26 = puVar51[-8];
          uVar27 = puVar51[-7];
          uVar28 = puVar51[-6];
          uVar29 = puVar51[-5];
          uVar30 = puVar51[-4];
          uVar31 = puVar51[-3];
          uVar32 = puVar51[-2];
          uVar33 = puVar51[-1];
          *puVar52 = *puVar50;
          puVar53[-0x1f] = uVar3;
          puVar53[-0x1e] = uVar4;
          puVar53[-0x1d] = uVar5;
          puVar53[-0x1c] = uVar6;
          puVar53[-0x1b] = uVar7;
          puVar53[-0x1a] = uVar8;
          puVar53[-0x19] = uVar9;
          puVar53[-0x18] = uVar10;
          puVar53[-0x17] = uVar11;
          puVar53[-0x16] = uVar12;
          puVar53[-0x15] = uVar13;
          puVar53[-0x14] = uVar14;
          puVar53[-0x13] = uVar15;
          puVar53[-0x12] = uVar16;
          puVar53[-0x11] = uVar17;
          puVar53[-0x10] = uVar18;
          puVar53[-0xf] = uVar19;
          puVar53[-0xe] = uVar20;
          puVar53[-0xd] = uVar21;
          puVar53[-0xc] = uVar22;
          puVar53[-0xb] = uVar23;
          puVar53[-10] = uVar24;
          puVar53[-9] = uVar25;
          puVar53[-8] = uVar26;
          puVar53[-7] = uVar27;
          puVar53[-6] = uVar28;
          puVar53[-5] = uVar29;
          puVar53[-4] = uVar30;
          puVar53[-3] = uVar31;
          puVar53[-2] = uVar32;
          puVar53[-1] = uVar33;
          uVar47 = uVar47 - 0x80;
          puVar51 = puVar50;
          puVar53 = puVar52;
        } while ((uVar47 & 0xffffff80) != 0);
        puVar51 = puVar50;
        puVar53 = puVar52;
        if (0x1f < uVar47) {
          do {
            puVar50 = puVar51 + -8;
            puVar52 = puVar53 + -8;
            uVar3 = puVar51[-7];
            uVar4 = puVar51[-6];
            uVar5 = puVar51[-5];
            uVar6 = puVar51[-4];
            uVar7 = puVar51[-3];
            uVar8 = puVar51[-2];
            uVar9 = puVar51[-1];
            *puVar52 = *puVar50;
            puVar53[-7] = uVar3;
            puVar53[-6] = uVar4;
            puVar53[-5] = uVar5;
            puVar53[-4] = uVar6;
            puVar53[-3] = uVar7;
            puVar53[-2] = uVar8;
            puVar53[-1] = uVar9;
            uVar47 = uVar47 - 0x20;
            puVar51 = puVar50;
            puVar53 = puVar52;
          } while ((uVar47 & 0xffffffe0) != 0);
        }
      }
    }
    for (; (uVar47 & 0xfffffffc) != 0; uVar47 = uVar47 - 4) {
      puVar52 = puVar52 + -1;
      puVar50 = puVar50 + -1;
      *puVar52 = *puVar50;
    }
    for (; uVar47 != 0; uVar47 = uVar47 - 1) {
      puVar52 = (undefined4 *)((int)puVar52 - 1);
      puVar50 = (undefined4 *)((int)puVar50 + -1);
      *(undefined1 *)puVar52 = *(undefined1 *)puVar50;
    }
    return CONCAT44(uVar48,param_1);
  }
  uVar47 = param_3;
  puVar54 = param_1;
  if (0x1f < param_3) {
    if (param_3 < 0x80) {
      if ((DAT_10023010 >> 1 & 1) != 0) {
LAB_100190bd:
        if (uVar47 == 0) goto LAB_10019120;
        for (uVar48 = uVar47 >> 5; param_3 = 0, uVar48 != 0; uVar48 = uVar48 - 1) {
          uVar55 = param_2[1];
          uVar2 = param_2[2];
          uVar34 = param_2[3];
          uVar35 = param_2[4];
          uVar36 = param_2[5];
          uVar37 = param_2[6];
          uVar38 = param_2[7];
          *puVar54 = *param_2;
          puVar54[1] = uVar55;
          puVar54[2] = uVar2;
          puVar54[3] = uVar34;
          puVar54[4] = uVar35;
          puVar54[5] = uVar36;
          puVar54[6] = uVar37;
          puVar54[7] = uVar38;
          param_2 = param_2 + 8;
          puVar54 = puVar54 + 8;
        }
        goto LAB_100190eb;
      }
joined_r0x10018e1d:
      for (; ((uint)puVar54 & 3) != 0; puVar54 = (uint *)((int)puVar54 + 1)) {
        *(char *)puVar54 = (char)*param_2;
        param_3 = param_3 - 1;
        param_2 = (uint *)((int)param_2 + 1);
      }
    }
    else {
      if ((DAT_10023b78 >> 1 & 1) != 0) {
        for (; uVar47 != 0; uVar47 = uVar47 - 1) {
          *(char *)puVar54 = (char)*param_2;
          param_2 = (uint *)((int)param_2 + 1);
          puVar54 = (uint *)((int)puVar54 + 1);
        }
        return CONCAT44(param_3,param_1);
      }
      if (((((uint)param_1 ^ (uint)param_2) & 0xf) == 0) && ((DAT_10023010 >> 1 & 1) != 0)) {
        if (((uint)param_2 & 0xf) != 0) {
          uVar48 = 0x10 - ((uint)param_2 & 0xf);
          param_3 = param_3 - uVar48;
          for (uVar47 = uVar48 & 3; uVar47 != 0; uVar47 = uVar47 - 1) {
            *(char *)puVar54 = (char)*param_2;
            param_2 = (uint *)((int)param_2 + 1);
            puVar54 = (uint *)((int)puVar54 + 1);
          }
          for (uVar48 = uVar48 >> 2; uVar48 != 0; uVar48 = uVar48 - 1) {
            *puVar54 = *param_2;
            param_2 = param_2 + 1;
            puVar54 = puVar54 + 1;
          }
        }
        uVar47 = param_3 & 0x7f;
        for (uVar48 = param_3 >> 7; param_3 = 0, uVar48 != 0; uVar48 = uVar48 - 1) {
          uVar55 = param_2[1];
          uVar2 = param_2[2];
          uVar34 = param_2[3];
          uVar35 = param_2[4];
          uVar36 = param_2[5];
          uVar37 = param_2[6];
          uVar38 = param_2[7];
          uVar39 = param_2[8];
          uVar40 = param_2[9];
          uVar41 = param_2[10];
          uVar42 = param_2[0xb];
          uVar43 = param_2[0xc];
          uVar44 = param_2[0xd];
          uVar45 = param_2[0xe];
          uVar46 = param_2[0xf];
          *puVar54 = *param_2;
          puVar54[1] = uVar55;
          puVar54[2] = uVar2;
          puVar54[3] = uVar34;
          puVar54[4] = uVar35;
          puVar54[5] = uVar36;
          puVar54[6] = uVar37;
          puVar54[7] = uVar38;
          puVar54[8] = uVar39;
          puVar54[9] = uVar40;
          puVar54[10] = uVar41;
          puVar54[0xb] = uVar42;
          puVar54[0xc] = uVar43;
          puVar54[0xd] = uVar44;
          puVar54[0xe] = uVar45;
          puVar54[0xf] = uVar46;
          uVar55 = param_2[0x11];
          uVar2 = param_2[0x12];
          uVar34 = param_2[0x13];
          uVar35 = param_2[0x14];
          uVar36 = param_2[0x15];
          uVar37 = param_2[0x16];
          uVar38 = param_2[0x17];
          uVar39 = param_2[0x18];
          uVar40 = param_2[0x19];
          uVar41 = param_2[0x1a];
          uVar42 = param_2[0x1b];
          uVar43 = param_2[0x1c];
          uVar44 = param_2[0x1d];
          uVar45 = param_2[0x1e];
          uVar46 = param_2[0x1f];
          puVar54[0x10] = param_2[0x10];
          puVar54[0x11] = uVar55;
          puVar54[0x12] = uVar2;
          puVar54[0x13] = uVar34;
          puVar54[0x14] = uVar35;
          puVar54[0x15] = uVar36;
          puVar54[0x16] = uVar37;
          puVar54[0x17] = uVar38;
          puVar54[0x18] = uVar39;
          puVar54[0x19] = uVar40;
          puVar54[0x1a] = uVar41;
          puVar54[0x1b] = uVar42;
          puVar54[0x1c] = uVar43;
          puVar54[0x1d] = uVar44;
          puVar54[0x1e] = uVar45;
          puVar54[0x1f] = uVar46;
          param_2 = param_2 + 0x20;
          puVar54 = puVar54 + 0x20;
        }
        goto LAB_100190bd;
      }
      if (((DAT_10023b78 & 1) == 0) || (((uint)param_1 & 3) != 0)) goto joined_r0x10018e1d;
      if (((uint)param_2 & 3) == 0) {
        if (((uint)param_1 >> 2 & 1) != 0) {
          uVar47 = *param_2;
          param_3 = param_3 - 4;
          param_2 = param_2 + 1;
          *param_1 = uVar47;
          param_1 = param_1 + 1;
        }
        if (((uint)param_1 >> 3 & 1) != 0) {
          uVar1 = *(undefined8 *)param_2;
          param_3 = param_3 - 8;
          param_2 = param_2 + 2;
          *(undefined8 *)param_1 = uVar1;
          param_1 = param_1 + 2;
        }
        if (((uint)param_2 & 7) == 0) {
          puVar54 = param_2 + -2;
          uVar47 = *param_2;
          uVar48 = param_2[1];
          do {
            puVar49 = puVar54;
            uVar34 = puVar49[8];
            uVar35 = puVar49[9];
            param_3 = param_3 - 0x30;
            uVar36 = puVar49[6];
            uVar37 = puVar49[7];
            uVar38 = puVar49[8];
            uVar39 = puVar49[9];
            uVar55 = puVar49[0xe];
            uVar2 = puVar49[0xf];
            uVar40 = puVar49[10];
            uVar41 = puVar49[0xb];
            uVar42 = puVar49[0xc];
            uVar43 = puVar49[0xd];
            param_1[2] = uVar47;
            param_1[3] = uVar48;
            param_1[4] = uVar34;
            param_1[5] = uVar35;
            param_1[6] = uVar36;
            param_1[7] = uVar37;
            param_1[8] = uVar38;
            param_1[9] = uVar39;
            param_1[10] = uVar40;
            param_1[0xb] = uVar41;
            param_1[0xc] = uVar42;
            param_1[0xd] = uVar43;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar55;
            uVar48 = uVar2;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xe;
        }
        else if (((uint)param_2 >> 3 & 1) == 0) {
          puVar54 = param_2 + -1;
          uVar47 = *param_2;
          uVar48 = param_2[1];
          uVar55 = param_2[2];
          do {
            puVar49 = puVar54;
            uVar36 = puVar49[8];
            param_3 = param_3 - 0x30;
            uVar37 = puVar49[5];
            uVar38 = puVar49[6];
            uVar39 = puVar49[7];
            uVar40 = puVar49[8];
            uVar2 = puVar49[0xd];
            uVar34 = puVar49[0xe];
            uVar35 = puVar49[0xf];
            uVar41 = puVar49[9];
            uVar42 = puVar49[10];
            uVar43 = puVar49[0xb];
            uVar44 = puVar49[0xc];
            param_1[1] = uVar47;
            param_1[2] = uVar48;
            param_1[3] = uVar55;
            param_1[4] = uVar36;
            param_1[5] = uVar37;
            param_1[6] = uVar38;
            param_1[7] = uVar39;
            param_1[8] = uVar40;
            param_1[9] = uVar41;
            param_1[10] = uVar42;
            param_1[0xb] = uVar43;
            param_1[0xc] = uVar44;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar2;
            uVar48 = uVar34;
            uVar55 = uVar35;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xd;
        }
        else {
          puVar54 = param_2 + -3;
          uVar47 = *param_2;
          do {
            puVar49 = puVar54;
            uVar55 = puVar49[8];
            uVar2 = puVar49[9];
            uVar34 = puVar49[10];
            param_3 = param_3 - 0x30;
            uVar35 = puVar49[7];
            uVar36 = puVar49[8];
            uVar37 = puVar49[9];
            uVar38 = puVar49[10];
            uVar48 = puVar49[0xf];
            uVar39 = puVar49[0xb];
            uVar40 = puVar49[0xc];
            uVar41 = puVar49[0xd];
            uVar42 = puVar49[0xe];
            param_1[3] = uVar47;
            param_1[4] = uVar55;
            param_1[5] = uVar2;
            param_1[6] = uVar34;
            param_1[7] = uVar35;
            param_1[8] = uVar36;
            param_1[9] = uVar37;
            param_1[10] = uVar38;
            param_1[0xb] = uVar39;
            param_1[0xc] = uVar40;
            param_1[0xd] = uVar41;
            param_1[0xe] = uVar42;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar48;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xf;
        }
        for (; 0xf < (int)param_3; param_3 = param_3 - 0x10) {
          uVar47 = *puVar49;
          uVar48 = puVar49[1];
          uVar55 = puVar49[2];
          uVar2 = puVar49[3];
          puVar49 = puVar49 + 4;
          *param_1 = uVar47;
          param_1[1] = uVar48;
          param_1[2] = uVar55;
          param_1[3] = uVar2;
          param_1 = param_1 + 4;
        }
        if ((param_3 >> 2 & 1) != 0) {
          uVar47 = *puVar49;
          param_3 = param_3 - 4;
          puVar49 = puVar49 + 1;
          *param_1 = uVar47;
          param_1 = param_1 + 1;
        }
        if ((param_3 >> 3 & 1) != 0) {
          param_3 = param_3 - 8;
          *(undefined8 *)param_1 = *(undefined8 *)puVar49;
        }
                    // WARNING: Could not recover jumptable at 0x10018e15. Too many branches
                    // WARNING: Treating indirect jump as call
        uVar56 = (*(code *)(&switchD_10018e45::switchdataD_10018e54)[param_3])();
        return uVar56;
      }
    }
    uVar47 = param_3;
    if (0x1f < param_3) {
      for (uVar47 = param_3 >> 2; uVar47 != 0; uVar47 = uVar47 - 1) {
        *puVar54 = *param_2;
        param_2 = param_2 + 1;
        puVar54 = puVar54 + 1;
      }
      switch(param_3 & 3) {
      case 0:
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 1:
        *(char *)puVar54 = (char)*param_2;
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 2:
        *(char *)puVar54 = (char)*param_2;
        *(undefined1 *)((int)puVar54 + 1) = *(undefined1 *)((int)param_2 + 1);
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 3:
        *(char *)puVar54 = (char)*param_2;
        *(undefined1 *)((int)puVar54 + 1) = *(undefined1 *)((int)param_2 + 1);
        *(undefined1 *)((int)puVar54 + 2) = *(undefined1 *)((int)param_2 + 2);
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      }
    }
  }
LAB_100190eb:
  if ((uVar47 & 0x1f) != 0) {
    for (uVar48 = (uVar47 & 0x1f) >> 2; uVar48 != 0; uVar48 = uVar48 - 1) {
      param_3 = *param_2;
      *puVar54 = param_3;
      puVar54 = puVar54 + 1;
      param_2 = param_2 + 1;
    }
    for (uVar47 = uVar47 & 3; uVar47 != 0; uVar47 = uVar47 - 1) {
      *(char *)puVar54 = (char)*param_2;
      param_2 = (uint *)((int)param_2 + 1);
      puVar54 = (uint *)((int)puVar54 + 1);
    }
  }
LAB_10019120:
  return CONCAT44(param_3,param_1);
}



ulonglong __cdecl FUN_10019170(uint *param_1,uint *param_2,uint param_3)

{
  undefined8 uVar1;
  uint uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  undefined4 uVar12;
  undefined4 uVar13;
  undefined4 uVar14;
  undefined4 uVar15;
  undefined4 uVar16;
  undefined4 uVar17;
  undefined4 uVar18;
  undefined4 uVar19;
  undefined4 uVar20;
  undefined4 uVar21;
  undefined4 uVar22;
  undefined4 uVar23;
  undefined4 uVar24;
  undefined4 uVar25;
  undefined4 uVar26;
  undefined4 uVar27;
  undefined4 uVar28;
  undefined4 uVar29;
  undefined4 uVar30;
  undefined4 uVar31;
  undefined4 uVar32;
  undefined4 uVar33;
  uint uVar34;
  uint uVar35;
  uint uVar36;
  uint uVar37;
  uint uVar38;
  uint uVar39;
  uint uVar40;
  uint uVar41;
  uint uVar42;
  uint uVar43;
  uint uVar44;
  uint uVar45;
  uint uVar46;
  uint uVar47;
  uint uVar48;
  uint *puVar49;
  undefined4 *puVar50;
  undefined4 *puVar51;
  undefined4 *puVar52;
  undefined4 *puVar53;
  uint *puVar54;
  uint uVar55;
  ulonglong uVar56;
  
  if ((param_2 < param_1) && (param_1 < (uint *)(param_3 + (int)param_2))) {
    puVar50 = (undefined4 *)(param_3 + (int)param_2);
    puVar52 = (undefined4 *)(param_3 + (int)param_1);
    uVar47 = param_3;
    uVar48 = param_3;
    if (0x1f < param_3) {
      if ((DAT_10023010 >> 1 & 1) == 0) {
        if (((uint)puVar52 & 3) != 0) {
          uVar47 = (uint)puVar52 & 3;
          param_3 = param_3 - uVar47;
          do {
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            puVar50 = (undefined4 *)((int)puVar50 + -1);
            puVar52 = (undefined4 *)((int)puVar52 - 1);
            uVar47 = uVar47 - 1;
            uVar48 = 0;
          } while (uVar47 != 0);
        }
        uVar47 = param_3;
        if (0x1f < param_3) {
          uVar47 = param_3 >> 2;
          while( true ) {
            if (uVar47 == 0) break;
            uVar47 = uVar47 - 1;
            puVar52[-1] = puVar50[-1];
            puVar50 = puVar50 + -1;
            puVar52 = puVar52 + -1;
          }
          switch(param_3 & 3) {
          case 0:
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 1:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 2:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            *(undefined1 *)((int)puVar52 - 2) = *(undefined1 *)((int)puVar50 + -2);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          case 3:
            *(undefined1 *)((int)puVar52 - 1) = *(undefined1 *)((int)puVar50 + -1);
            *(undefined1 *)((int)puVar52 - 2) = *(undefined1 *)((int)puVar50 + -2);
            *(undefined1 *)((int)puVar52 - 3) = *(undefined1 *)((int)puVar50 + -3);
            return CONCAT44(param_3,param_1) & 0x3ffffffff;
          }
        }
      }
      else {
        while (puVar51 = puVar50, puVar53 = puVar52, ((uint)puVar52 & 0xf) != 0) {
          puVar50 = (undefined4 *)((int)puVar50 + -1);
          puVar52 = (undefined4 *)((int)puVar52 + -1);
          *(undefined1 *)puVar52 = *(undefined1 *)puVar50;
          uVar47 = uVar47 - 1;
        }
        do {
          puVar50 = puVar51;
          puVar52 = puVar53;
          if (uVar47 < 0x80) break;
          puVar50 = puVar51 + -0x20;
          puVar52 = puVar53 + -0x20;
          uVar3 = puVar51[-0x1f];
          uVar4 = puVar51[-0x1e];
          uVar5 = puVar51[-0x1d];
          uVar6 = puVar51[-0x1c];
          uVar7 = puVar51[-0x1b];
          uVar8 = puVar51[-0x1a];
          uVar9 = puVar51[-0x19];
          uVar10 = puVar51[-0x18];
          uVar11 = puVar51[-0x17];
          uVar12 = puVar51[-0x16];
          uVar13 = puVar51[-0x15];
          uVar14 = puVar51[-0x14];
          uVar15 = puVar51[-0x13];
          uVar16 = puVar51[-0x12];
          uVar17 = puVar51[-0x11];
          uVar18 = puVar51[-0x10];
          uVar19 = puVar51[-0xf];
          uVar20 = puVar51[-0xe];
          uVar21 = puVar51[-0xd];
          uVar22 = puVar51[-0xc];
          uVar23 = puVar51[-0xb];
          uVar24 = puVar51[-10];
          uVar25 = puVar51[-9];
          uVar26 = puVar51[-8];
          uVar27 = puVar51[-7];
          uVar28 = puVar51[-6];
          uVar29 = puVar51[-5];
          uVar30 = puVar51[-4];
          uVar31 = puVar51[-3];
          uVar32 = puVar51[-2];
          uVar33 = puVar51[-1];
          *puVar52 = *puVar50;
          puVar53[-0x1f] = uVar3;
          puVar53[-0x1e] = uVar4;
          puVar53[-0x1d] = uVar5;
          puVar53[-0x1c] = uVar6;
          puVar53[-0x1b] = uVar7;
          puVar53[-0x1a] = uVar8;
          puVar53[-0x19] = uVar9;
          puVar53[-0x18] = uVar10;
          puVar53[-0x17] = uVar11;
          puVar53[-0x16] = uVar12;
          puVar53[-0x15] = uVar13;
          puVar53[-0x14] = uVar14;
          puVar53[-0x13] = uVar15;
          puVar53[-0x12] = uVar16;
          puVar53[-0x11] = uVar17;
          puVar53[-0x10] = uVar18;
          puVar53[-0xf] = uVar19;
          puVar53[-0xe] = uVar20;
          puVar53[-0xd] = uVar21;
          puVar53[-0xc] = uVar22;
          puVar53[-0xb] = uVar23;
          puVar53[-10] = uVar24;
          puVar53[-9] = uVar25;
          puVar53[-8] = uVar26;
          puVar53[-7] = uVar27;
          puVar53[-6] = uVar28;
          puVar53[-5] = uVar29;
          puVar53[-4] = uVar30;
          puVar53[-3] = uVar31;
          puVar53[-2] = uVar32;
          puVar53[-1] = uVar33;
          uVar47 = uVar47 - 0x80;
          puVar51 = puVar50;
          puVar53 = puVar52;
        } while ((uVar47 & 0xffffff80) != 0);
        puVar51 = puVar50;
        puVar53 = puVar52;
        if (0x1f < uVar47) {
          do {
            puVar50 = puVar51 + -8;
            puVar52 = puVar53 + -8;
            uVar3 = puVar51[-7];
            uVar4 = puVar51[-6];
            uVar5 = puVar51[-5];
            uVar6 = puVar51[-4];
            uVar7 = puVar51[-3];
            uVar8 = puVar51[-2];
            uVar9 = puVar51[-1];
            *puVar52 = *puVar50;
            puVar53[-7] = uVar3;
            puVar53[-6] = uVar4;
            puVar53[-5] = uVar5;
            puVar53[-4] = uVar6;
            puVar53[-3] = uVar7;
            puVar53[-2] = uVar8;
            puVar53[-1] = uVar9;
            uVar47 = uVar47 - 0x20;
            puVar51 = puVar50;
            puVar53 = puVar52;
          } while ((uVar47 & 0xffffffe0) != 0);
        }
      }
    }
    for (; (uVar47 & 0xfffffffc) != 0; uVar47 = uVar47 - 4) {
      puVar52 = puVar52 + -1;
      puVar50 = puVar50 + -1;
      *puVar52 = *puVar50;
    }
    for (; uVar47 != 0; uVar47 = uVar47 - 1) {
      puVar52 = (undefined4 *)((int)puVar52 - 1);
      puVar50 = (undefined4 *)((int)puVar50 + -1);
      *(undefined1 *)puVar52 = *(undefined1 *)puVar50;
    }
    return CONCAT44(uVar48,param_1);
  }
  uVar47 = param_3;
  puVar54 = param_1;
  if (0x1f < param_3) {
    if (param_3 < 0x80) {
      if ((DAT_10023010 >> 1 & 1) != 0) {
LAB_1001963d:
        if (uVar47 == 0) goto LAB_100196a0;
        for (uVar48 = uVar47 >> 5; param_3 = 0, uVar48 != 0; uVar48 = uVar48 - 1) {
          uVar55 = param_2[1];
          uVar2 = param_2[2];
          uVar34 = param_2[3];
          uVar35 = param_2[4];
          uVar36 = param_2[5];
          uVar37 = param_2[6];
          uVar38 = param_2[7];
          *puVar54 = *param_2;
          puVar54[1] = uVar55;
          puVar54[2] = uVar2;
          puVar54[3] = uVar34;
          puVar54[4] = uVar35;
          puVar54[5] = uVar36;
          puVar54[6] = uVar37;
          puVar54[7] = uVar38;
          param_2 = param_2 + 8;
          puVar54 = puVar54 + 8;
        }
        goto LAB_1001966b;
      }
joined_r0x1001939d:
      for (; ((uint)puVar54 & 3) != 0; puVar54 = (uint *)((int)puVar54 + 1)) {
        *(char *)puVar54 = (char)*param_2;
        param_3 = param_3 - 1;
        param_2 = (uint *)((int)param_2 + 1);
      }
    }
    else {
      if ((DAT_10023b78 >> 1 & 1) != 0) {
        for (; uVar47 != 0; uVar47 = uVar47 - 1) {
          *(char *)puVar54 = (char)*param_2;
          param_2 = (uint *)((int)param_2 + 1);
          puVar54 = (uint *)((int)puVar54 + 1);
        }
        return CONCAT44(param_3,param_1);
      }
      if (((((uint)param_1 ^ (uint)param_2) & 0xf) == 0) && ((DAT_10023010 >> 1 & 1) != 0)) {
        if (((uint)param_2 & 0xf) != 0) {
          uVar48 = 0x10 - ((uint)param_2 & 0xf);
          param_3 = param_3 - uVar48;
          for (uVar47 = uVar48 & 3; uVar47 != 0; uVar47 = uVar47 - 1) {
            *(char *)puVar54 = (char)*param_2;
            param_2 = (uint *)((int)param_2 + 1);
            puVar54 = (uint *)((int)puVar54 + 1);
          }
          for (uVar48 = uVar48 >> 2; uVar48 != 0; uVar48 = uVar48 - 1) {
            *puVar54 = *param_2;
            param_2 = param_2 + 1;
            puVar54 = puVar54 + 1;
          }
        }
        uVar47 = param_3 & 0x7f;
        for (uVar48 = param_3 >> 7; param_3 = 0, uVar48 != 0; uVar48 = uVar48 - 1) {
          uVar55 = param_2[1];
          uVar2 = param_2[2];
          uVar34 = param_2[3];
          uVar35 = param_2[4];
          uVar36 = param_2[5];
          uVar37 = param_2[6];
          uVar38 = param_2[7];
          uVar39 = param_2[8];
          uVar40 = param_2[9];
          uVar41 = param_2[10];
          uVar42 = param_2[0xb];
          uVar43 = param_2[0xc];
          uVar44 = param_2[0xd];
          uVar45 = param_2[0xe];
          uVar46 = param_2[0xf];
          *puVar54 = *param_2;
          puVar54[1] = uVar55;
          puVar54[2] = uVar2;
          puVar54[3] = uVar34;
          puVar54[4] = uVar35;
          puVar54[5] = uVar36;
          puVar54[6] = uVar37;
          puVar54[7] = uVar38;
          puVar54[8] = uVar39;
          puVar54[9] = uVar40;
          puVar54[10] = uVar41;
          puVar54[0xb] = uVar42;
          puVar54[0xc] = uVar43;
          puVar54[0xd] = uVar44;
          puVar54[0xe] = uVar45;
          puVar54[0xf] = uVar46;
          uVar55 = param_2[0x11];
          uVar2 = param_2[0x12];
          uVar34 = param_2[0x13];
          uVar35 = param_2[0x14];
          uVar36 = param_2[0x15];
          uVar37 = param_2[0x16];
          uVar38 = param_2[0x17];
          uVar39 = param_2[0x18];
          uVar40 = param_2[0x19];
          uVar41 = param_2[0x1a];
          uVar42 = param_2[0x1b];
          uVar43 = param_2[0x1c];
          uVar44 = param_2[0x1d];
          uVar45 = param_2[0x1e];
          uVar46 = param_2[0x1f];
          puVar54[0x10] = param_2[0x10];
          puVar54[0x11] = uVar55;
          puVar54[0x12] = uVar2;
          puVar54[0x13] = uVar34;
          puVar54[0x14] = uVar35;
          puVar54[0x15] = uVar36;
          puVar54[0x16] = uVar37;
          puVar54[0x17] = uVar38;
          puVar54[0x18] = uVar39;
          puVar54[0x19] = uVar40;
          puVar54[0x1a] = uVar41;
          puVar54[0x1b] = uVar42;
          puVar54[0x1c] = uVar43;
          puVar54[0x1d] = uVar44;
          puVar54[0x1e] = uVar45;
          puVar54[0x1f] = uVar46;
          param_2 = param_2 + 0x20;
          puVar54 = puVar54 + 0x20;
        }
        goto LAB_1001963d;
      }
      if (((DAT_10023b78 & 1) == 0) || (((uint)param_1 & 3) != 0)) goto joined_r0x1001939d;
      if (((uint)param_2 & 3) == 0) {
        if (((uint)param_1 >> 2 & 1) != 0) {
          uVar47 = *param_2;
          param_3 = param_3 - 4;
          param_2 = param_2 + 1;
          *param_1 = uVar47;
          param_1 = param_1 + 1;
        }
        if (((uint)param_1 >> 3 & 1) != 0) {
          uVar1 = *(undefined8 *)param_2;
          param_3 = param_3 - 8;
          param_2 = param_2 + 2;
          *(undefined8 *)param_1 = uVar1;
          param_1 = param_1 + 2;
        }
        if (((uint)param_2 & 7) == 0) {
          puVar54 = param_2 + -2;
          uVar47 = *param_2;
          uVar48 = param_2[1];
          do {
            puVar49 = puVar54;
            uVar34 = puVar49[8];
            uVar35 = puVar49[9];
            param_3 = param_3 - 0x30;
            uVar36 = puVar49[6];
            uVar37 = puVar49[7];
            uVar38 = puVar49[8];
            uVar39 = puVar49[9];
            uVar55 = puVar49[0xe];
            uVar2 = puVar49[0xf];
            uVar40 = puVar49[10];
            uVar41 = puVar49[0xb];
            uVar42 = puVar49[0xc];
            uVar43 = puVar49[0xd];
            param_1[2] = uVar47;
            param_1[3] = uVar48;
            param_1[4] = uVar34;
            param_1[5] = uVar35;
            param_1[6] = uVar36;
            param_1[7] = uVar37;
            param_1[8] = uVar38;
            param_1[9] = uVar39;
            param_1[10] = uVar40;
            param_1[0xb] = uVar41;
            param_1[0xc] = uVar42;
            param_1[0xd] = uVar43;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar55;
            uVar48 = uVar2;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xe;
        }
        else if (((uint)param_2 >> 3 & 1) == 0) {
          puVar54 = param_2 + -1;
          uVar47 = *param_2;
          uVar48 = param_2[1];
          uVar55 = param_2[2];
          do {
            puVar49 = puVar54;
            uVar36 = puVar49[8];
            param_3 = param_3 - 0x30;
            uVar37 = puVar49[5];
            uVar38 = puVar49[6];
            uVar39 = puVar49[7];
            uVar40 = puVar49[8];
            uVar2 = puVar49[0xd];
            uVar34 = puVar49[0xe];
            uVar35 = puVar49[0xf];
            uVar41 = puVar49[9];
            uVar42 = puVar49[10];
            uVar43 = puVar49[0xb];
            uVar44 = puVar49[0xc];
            param_1[1] = uVar47;
            param_1[2] = uVar48;
            param_1[3] = uVar55;
            param_1[4] = uVar36;
            param_1[5] = uVar37;
            param_1[6] = uVar38;
            param_1[7] = uVar39;
            param_1[8] = uVar40;
            param_1[9] = uVar41;
            param_1[10] = uVar42;
            param_1[0xb] = uVar43;
            param_1[0xc] = uVar44;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar2;
            uVar48 = uVar34;
            uVar55 = uVar35;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xd;
        }
        else {
          puVar54 = param_2 + -3;
          uVar47 = *param_2;
          do {
            puVar49 = puVar54;
            uVar55 = puVar49[8];
            uVar2 = puVar49[9];
            uVar34 = puVar49[10];
            param_3 = param_3 - 0x30;
            uVar35 = puVar49[7];
            uVar36 = puVar49[8];
            uVar37 = puVar49[9];
            uVar38 = puVar49[10];
            uVar48 = puVar49[0xf];
            uVar39 = puVar49[0xb];
            uVar40 = puVar49[0xc];
            uVar41 = puVar49[0xd];
            uVar42 = puVar49[0xe];
            param_1[3] = uVar47;
            param_1[4] = uVar55;
            param_1[5] = uVar2;
            param_1[6] = uVar34;
            param_1[7] = uVar35;
            param_1[8] = uVar36;
            param_1[9] = uVar37;
            param_1[10] = uVar38;
            param_1[0xb] = uVar39;
            param_1[0xc] = uVar40;
            param_1[0xd] = uVar41;
            param_1[0xe] = uVar42;
            param_1 = param_1 + 0xc;
            puVar54 = puVar49 + 0xc;
            uVar47 = uVar48;
          } while (0x2f < (int)param_3);
          puVar49 = puVar49 + 0xf;
        }
        for (; 0xf < (int)param_3; param_3 = param_3 - 0x10) {
          uVar47 = *puVar49;
          uVar48 = puVar49[1];
          uVar55 = puVar49[2];
          uVar2 = puVar49[3];
          puVar49 = puVar49 + 4;
          *param_1 = uVar47;
          param_1[1] = uVar48;
          param_1[2] = uVar55;
          param_1[3] = uVar2;
          param_1 = param_1 + 4;
        }
        if ((param_3 >> 2 & 1) != 0) {
          uVar47 = *puVar49;
          param_3 = param_3 - 4;
          puVar49 = puVar49 + 1;
          *param_1 = uVar47;
          param_1 = param_1 + 1;
        }
        if ((param_3 >> 3 & 1) != 0) {
          param_3 = param_3 - 8;
          *(undefined8 *)param_1 = *(undefined8 *)puVar49;
        }
                    // WARNING: Could not recover jumptable at 0x10019395. Too many branches
                    // WARNING: Treating indirect jump as call
        uVar56 = (*(code *)(&switchD_100193c5::switchdataD_100193d4)[param_3])();
        return uVar56;
      }
    }
    uVar47 = param_3;
    if (0x1f < param_3) {
      for (uVar47 = param_3 >> 2; uVar47 != 0; uVar47 = uVar47 - 1) {
        *puVar54 = *param_2;
        param_2 = param_2 + 1;
        puVar54 = puVar54 + 1;
      }
      switch(param_3 & 3) {
      case 0:
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 1:
        *(char *)puVar54 = (char)*param_2;
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 2:
        *(char *)puVar54 = (char)*param_2;
        *(undefined1 *)((int)puVar54 + 1) = *(undefined1 *)((int)param_2 + 1);
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      case 3:
        *(char *)puVar54 = (char)*param_2;
        *(undefined1 *)((int)puVar54 + 1) = *(undefined1 *)((int)param_2 + 1);
        *(undefined1 *)((int)puVar54 + 2) = *(undefined1 *)((int)param_2 + 2);
        return CONCAT44(param_3,param_1) & 0x3ffffffff;
      }
    }
  }
LAB_1001966b:
  if ((uVar47 & 0x1f) != 0) {
    for (uVar48 = (uVar47 & 0x1f) >> 2; uVar48 != 0; uVar48 = uVar48 - 1) {
      param_3 = *param_2;
      *puVar54 = param_3;
      puVar54 = puVar54 + 1;
      param_2 = param_2 + 1;
    }
    for (uVar47 = uVar47 & 3; uVar47 != 0; uVar47 = uVar47 - 1) {
      *(char *)puVar54 = (char)*param_2;
      param_2 = (uint *)((int)param_2 + 1);
      puVar54 = (uint *)((int)puVar54 + 1);
    }
  }
LAB_100196a0:
  return CONCAT44(param_3,param_1);
}



undefined1 (*) [16] __cdecl FUN_100196f0(undefined1 (*param_1) [16],byte param_2)

{
  byte bVar1;
  undefined1 *puVar2;
  uint uVar3;
  undefined1 (*pauVar4) [16];
  uint uVar5;
  int iVar6;
  undefined1 (*pauVar7) [16];
  char *pcVar8;
  byte *pbVar9;
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  byte *pbVar10;
  
  if (DAT_10023b74 != 0) {
    if (DAT_10023b74 < 2) {
      auVar14 = pshuflw(ZEXT216(CONCAT11(param_2,param_2)),ZEXT216(CONCAT11(param_2,param_2)),0);
      uVar3 = -1 << (sbyte)((uint)param_1 & 0xf);
      pcVar8 = (char *)((int)param_1 - ((uint)param_1 & 0xf));
      pauVar7 = (undefined1 (*) [16])0x0;
      while( true ) {
        auVar13[0] = -(*pcVar8 == '\0');
        auVar13[1] = -(pcVar8[1] == '\0');
        auVar13[2] = -(pcVar8[2] == '\0');
        auVar13[3] = -(pcVar8[3] == '\0');
        auVar13[4] = -(pcVar8[4] == '\0');
        auVar13[5] = -(pcVar8[5] == '\0');
        auVar13[6] = -(pcVar8[6] == '\0');
        auVar13[7] = -(pcVar8[7] == '\0');
        auVar13[8] = -(pcVar8[8] == '\0');
        auVar13[9] = -(pcVar8[9] == '\0');
        auVar13[10] = -(pcVar8[10] == '\0');
        auVar13[0xb] = -(pcVar8[0xb] == '\0');
        auVar13[0xc] = -(pcVar8[0xc] == '\0');
        auVar13[0xd] = -(pcVar8[0xd] == '\0');
        auVar13[0xe] = -(pcVar8[0xe] == '\0');
        auVar13[0xf] = -(pcVar8[0xf] == '\0');
        auVar12[0] = -(*pcVar8 == auVar14[0]);
        auVar12[1] = -(pcVar8[1] == auVar14[1]);
        auVar12[2] = -(pcVar8[2] == auVar14[2]);
        auVar12[3] = -(pcVar8[3] == auVar14[3]);
        auVar12[4] = -(pcVar8[4] == auVar14[4]);
        auVar12[5] = -(pcVar8[5] == auVar14[5]);
        auVar12[6] = -(pcVar8[6] == auVar14[6]);
        auVar12[7] = -(pcVar8[7] == auVar14[7]);
        auVar12[8] = -(pcVar8[8] == auVar14[0]);
        auVar12[9] = -(pcVar8[9] == auVar14[1]);
        auVar12[10] = -(pcVar8[10] == auVar14[2]);
        auVar12[0xb] = -(pcVar8[0xb] == auVar14[3]);
        auVar12[0xc] = -(pcVar8[0xc] == auVar14[4]);
        auVar12[0xd] = -(pcVar8[0xd] == auVar14[5]);
        auVar12[0xe] = -(pcVar8[0xe] == auVar14[6]);
        auVar12[0xf] = -(pcVar8[0xf] == auVar14[7]);
        uVar5 = (ushort)((ushort)(SUB161(auVar13 >> 7,0) & 1) |
                         (ushort)(SUB161(auVar13 >> 0xf,0) & 1) << 1 |
                         (ushort)(SUB161(auVar13 >> 0x17,0) & 1) << 2 |
                         (ushort)(SUB161(auVar13 >> 0x1f,0) & 1) << 3 |
                         (ushort)(SUB161(auVar13 >> 0x27,0) & 1) << 4 |
                         (ushort)(SUB161(auVar13 >> 0x2f,0) & 1) << 5 |
                         (ushort)(SUB161(auVar13 >> 0x37,0) & 1) << 6 |
                         (ushort)(SUB161(auVar13 >> 0x3f,0) & 1) << 7 |
                         (ushort)(SUB161(auVar13 >> 0x47,0) & 1) << 8 |
                         (ushort)(SUB161(auVar13 >> 0x4f,0) & 1) << 9 |
                         (ushort)(SUB161(auVar13 >> 0x57,0) & 1) << 10 |
                         (ushort)(SUB161(auVar13 >> 0x5f,0) & 1) << 0xb |
                         (ushort)(SUB161(auVar13 >> 0x67,0) & 1) << 0xc |
                         (ushort)(SUB161(auVar13 >> 0x6f,0) & 1) << 0xd |
                         (ushort)(SUB161(auVar13 >> 0x77,0) & 1) << 0xe |
                        (ushort)(auVar13[0xf] >> 7) << 0xf) & uVar3;
        if (uVar5 != 0) break;
        uVar3 = (ushort)((ushort)(SUB161(auVar12 >> 7,0) & 1) |
                         (ushort)(SUB161(auVar12 >> 0xf,0) & 1) << 1 |
                         (ushort)(SUB161(auVar12 >> 0x17,0) & 1) << 2 |
                         (ushort)(SUB161(auVar12 >> 0x1f,0) & 1) << 3 |
                         (ushort)(SUB161(auVar12 >> 0x27,0) & 1) << 4 |
                         (ushort)(SUB161(auVar12 >> 0x2f,0) & 1) << 5 |
                         (ushort)(SUB161(auVar12 >> 0x37,0) & 1) << 6 |
                         (ushort)(SUB161(auVar12 >> 0x3f,0) & 1) << 7 |
                         (ushort)(SUB161(auVar12 >> 0x47,0) & 1) << 8 |
                         (ushort)(SUB161(auVar12 >> 0x4f,0) & 1) << 9 |
                         (ushort)(SUB161(auVar12 >> 0x57,0) & 1) << 10 |
                         (ushort)(SUB161(auVar12 >> 0x5f,0) & 1) << 0xb |
                         (ushort)(SUB161(auVar12 >> 0x67,0) & 1) << 0xc |
                         (ushort)(SUB161(auVar12 >> 0x6f,0) & 1) << 0xd |
                         (ushort)(SUB161(auVar12 >> 0x77,0) & 1) << 0xe |
                        (ushort)(auVar12[0xf] >> 7) << 0xf) & uVar3;
        iVar6 = 0x1f;
        if (uVar3 != 0) {
          for (; uVar3 >> iVar6 == 0; iVar6 = iVar6 + -1) {
          }
        }
        if (uVar3 != 0) {
          pauVar7 = (undefined1 (*) [16])(pcVar8 + iVar6);
        }
        uVar3 = 0xffffffff;
        pcVar8 = pcVar8 + 0x10;
      }
      uVar3 = (uVar5 * 2 & uVar5 * -2) - 1 &
              (ushort)((ushort)(SUB161(auVar12 >> 7,0) & 1) |
                       (ushort)(SUB161(auVar12 >> 0xf,0) & 1) << 1 |
                       (ushort)(SUB161(auVar12 >> 0x17,0) & 1) << 2 |
                       (ushort)(SUB161(auVar12 >> 0x1f,0) & 1) << 3 |
                       (ushort)(SUB161(auVar12 >> 0x27,0) & 1) << 4 |
                       (ushort)(SUB161(auVar12 >> 0x2f,0) & 1) << 5 |
                       (ushort)(SUB161(auVar12 >> 0x37,0) & 1) << 6 |
                       (ushort)(SUB161(auVar12 >> 0x3f,0) & 1) << 7 |
                       (ushort)(SUB161(auVar12 >> 0x47,0) & 1) << 8 |
                       (ushort)(SUB161(auVar12 >> 0x4f,0) & 1) << 9 |
                       (ushort)(SUB161(auVar12 >> 0x57,0) & 1) << 10 |
                       (ushort)(SUB161(auVar12 >> 0x5f,0) & 1) << 0xb |
                       (ushort)(SUB161(auVar12 >> 0x67,0) & 1) << 0xc |
                       (ushort)(SUB161(auVar12 >> 0x6f,0) & 1) << 0xd |
                       (ushort)(SUB161(auVar12 >> 0x77,0) & 1) << 0xe |
                      (ushort)(auVar12[0xf] >> 7) << 0xf) & uVar3;
      iVar6 = 0x1f;
      if (uVar3 != 0) {
        for (; uVar3 >> iVar6 == 0; iVar6 = iVar6 + -1) {
        }
      }
      pauVar4 = (undefined1 (*) [16])(pcVar8 + iVar6);
      if (uVar3 == 0) {
        pauVar4 = pauVar7;
      }
      return pauVar4;
    }
    uVar3 = (uint)param_2;
    if (uVar3 == 0) {
      pcVar8 = (char *)((uint)param_1 & 0xfffffff0);
      auVar14[0] = -(*pcVar8 == '\0');
      auVar14[1] = -(pcVar8[1] == '\0');
      auVar14[2] = -(pcVar8[2] == '\0');
      auVar14[3] = -(pcVar8[3] == '\0');
      auVar14[4] = -(pcVar8[4] == '\0');
      auVar14[5] = -(pcVar8[5] == '\0');
      auVar14[6] = -(pcVar8[6] == '\0');
      auVar14[7] = -(pcVar8[7] == '\0');
      auVar14[8] = -(pcVar8[8] == '\0');
      auVar14[9] = -(pcVar8[9] == '\0');
      auVar14[10] = -(pcVar8[10] == '\0');
      auVar14[0xb] = -(pcVar8[0xb] == '\0');
      auVar14[0xc] = -(pcVar8[0xc] == '\0');
      auVar14[0xd] = -(pcVar8[0xd] == '\0');
      auVar14[0xe] = -(pcVar8[0xe] == '\0');
      auVar14[0xf] = -(pcVar8[0xf] == '\0');
      uVar3 = (uint)(ushort)((ushort)(SUB161(auVar14 >> 7,0) & 1) |
                             (ushort)(SUB161(auVar14 >> 0xf,0) & 1) << 1 |
                             (ushort)(SUB161(auVar14 >> 0x17,0) & 1) << 2 |
                             (ushort)(SUB161(auVar14 >> 0x1f,0) & 1) << 3 |
                             (ushort)(SUB161(auVar14 >> 0x27,0) & 1) << 4 |
                             (ushort)(SUB161(auVar14 >> 0x2f,0) & 1) << 5 |
                             (ushort)(SUB161(auVar14 >> 0x37,0) & 1) << 6 |
                             (ushort)(SUB161(auVar14 >> 0x3f,0) & 1) << 7 |
                             (ushort)(SUB161(auVar14 >> 0x47,0) & 1) << 8 |
                             (ushort)(SUB161(auVar14 >> 0x4f,0) & 1) << 9 |
                             (ushort)(SUB161(auVar14 >> 0x57,0) & 1) << 10 |
                             (ushort)(SUB161(auVar14 >> 0x5f,0) & 1) << 0xb |
                             (ushort)(SUB161(auVar14 >> 0x67,0) & 1) << 0xc |
                             (ushort)(SUB161(auVar14 >> 0x6f,0) & 1) << 0xd |
                             (ushort)(SUB161(auVar14 >> 0x77,0) & 1) << 0xe |
                            (ushort)(auVar14[0xf] >> 7) << 0xf) & -1 << ((byte)param_1 & 0xf);
      while (uVar3 == 0) {
        auVar11[0] = -(pcVar8[0x10] == '\0');
        auVar11[1] = -(pcVar8[0x11] == '\0');
        auVar11[2] = -(pcVar8[0x12] == '\0');
        auVar11[3] = -(pcVar8[0x13] == '\0');
        auVar11[4] = -(pcVar8[0x14] == '\0');
        auVar11[5] = -(pcVar8[0x15] == '\0');
        auVar11[6] = -(pcVar8[0x16] == '\0');
        auVar11[7] = -(pcVar8[0x17] == '\0');
        auVar11[8] = -(pcVar8[0x18] == '\0');
        auVar11[9] = -(pcVar8[0x19] == '\0');
        auVar11[10] = -(pcVar8[0x1a] == '\0');
        auVar11[0xb] = -(pcVar8[0x1b] == '\0');
        auVar11[0xc] = -(pcVar8[0x1c] == '\0');
        auVar11[0xd] = -(pcVar8[0x1d] == '\0');
        auVar11[0xe] = -(pcVar8[0x1e] == '\0');
        auVar11[0xf] = -(pcVar8[0x1f] == '\0');
        pcVar8 = pcVar8 + 0x10;
        uVar3 = (uint)(ushort)((ushort)(SUB161(auVar11 >> 7,0) & 1) |
                               (ushort)(SUB161(auVar11 >> 0xf,0) & 1) << 1 |
                               (ushort)(SUB161(auVar11 >> 0x17,0) & 1) << 2 |
                               (ushort)(SUB161(auVar11 >> 0x1f,0) & 1) << 3 |
                               (ushort)(SUB161(auVar11 >> 0x27,0) & 1) << 4 |
                               (ushort)(SUB161(auVar11 >> 0x2f,0) & 1) << 5 |
                               (ushort)(SUB161(auVar11 >> 0x37,0) & 1) << 6 |
                               (ushort)(SUB161(auVar11 >> 0x3f,0) & 1) << 7 |
                               (ushort)(SUB161(auVar11 >> 0x47,0) & 1) << 8 |
                               (ushort)(SUB161(auVar11 >> 0x4f,0) & 1) << 9 |
                               (ushort)(SUB161(auVar11 >> 0x57,0) & 1) << 10 |
                               (ushort)(SUB161(auVar11 >> 0x5f,0) & 1) << 0xb |
                               (ushort)(SUB161(auVar11 >> 0x67,0) & 1) << 0xc |
                               (ushort)(SUB161(auVar11 >> 0x6f,0) & 1) << 0xd |
                               (ushort)(SUB161(auVar11 >> 0x77,0) & 1) << 0xe |
                              (ushort)(auVar11[0xf] >> 7) << 0xf);
      }
      iVar6 = 0;
      if (uVar3 != 0) {
        for (; (uVar3 >> iVar6 & 1) == 0; iVar6 = iVar6 + 1) {
        }
      }
      pauVar7 = (undefined1 (*) [16])(pcVar8 + iVar6);
    }
    else {
      pauVar7 = (undefined1 (*) [16])0x0;
      for (; ((uint)param_1 & 0xf) != 0; param_1 = (undefined1 (*) [16])(*param_1 + 1)) {
        if ((byte)(*param_1)[0] == uVar3) {
          pauVar7 = param_1;
        }
        if ((byte)(*param_1)[0] == 0) {
          return pauVar7;
        }
      }
      do {
        pauVar4 = param_1 + 1;
        iVar6 = pcmpistri(ZEXT416(uVar3),*param_1,0x40);
        if ((undefined1 (*) [16])0xffffffef < param_1) {
          pauVar7 = (undefined1 (*) [16])(*param_1 + iVar6);
        }
        param_1 = pauVar4;
      } while (pauVar4 != (undefined1 (*) [16])0x0);
    }
    return pauVar7;
  }
  iVar6 = -1;
  do {
    pauVar7 = param_1;
    if (iVar6 == 0) break;
    iVar6 = iVar6 + -1;
    pauVar7 = (undefined1 (*) [16])(*param_1 + 1);
    puVar2 = *param_1;
    param_1 = pauVar7;
  } while (*puVar2 != '\0');
  iVar6 = -(iVar6 + 1);
  pbVar10 = pauVar7[-1] + 0xf;
  do {
    pbVar9 = pbVar10;
    if (iVar6 == 0) break;
    iVar6 = iVar6 + -1;
    pbVar9 = pbVar10 + -1;
    bVar1 = *pbVar10;
    pbVar10 = pbVar9;
  } while (param_2 != bVar1);
  pauVar7 = (undefined1 (*) [16])(pbVar9 + 1);
  if ((*pauVar7)[0] != param_2) {
    pauVar7 = (undefined1 (*) [16])0x0;
  }
  return pauVar7;
}



undefined8 FUN_10019960(uint param_1,uint param_2,uint param_3,uint param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  bool bVar10;
  char cVar11;
  uint uVar9;
  
  cVar11 = (int)param_2 < 0;
  if ((bool)cVar11) {
    bVar10 = param_1 != 0;
    param_1 = -param_1;
    param_2 = -(uint)bVar10 - param_2;
  }
  if ((int)param_4 < 0) {
    cVar11 = cVar11 + '\x01';
    bVar10 = param_3 != 0;
    param_3 = -param_3;
    param_4 = -(uint)bVar10 - param_4;
  }
  uVar3 = param_1;
  uVar5 = param_3;
  uVar6 = param_2;
  uVar9 = param_4;
  if (param_4 == 0) {
    uVar3 = param_2 / param_3;
    iVar4 = (int)(((ulonglong)param_2 % (ulonglong)param_3 << 0x20 | (ulonglong)param_1) /
                 (ulonglong)param_3);
  }
  else {
    do {
      uVar8 = uVar9 >> 1;
      uVar5 = uVar5 >> 1 | (uint)((uVar9 & 1) != 0) << 0x1f;
      uVar7 = uVar6 >> 1;
      uVar3 = uVar3 >> 1 | (uint)((uVar6 & 1) != 0) << 0x1f;
      uVar6 = uVar7;
      uVar9 = uVar8;
    } while (uVar8 != 0);
    uVar1 = CONCAT44(uVar7,uVar3) / (ulonglong)uVar5;
    iVar4 = (int)uVar1;
    lVar2 = (ulonglong)param_3 * (uVar1 & 0xffffffff);
    uVar3 = (uint)((ulonglong)lVar2 >> 0x20);
    uVar5 = uVar3 + iVar4 * param_4;
    if (((CARRY4(uVar3,iVar4 * param_4)) || (param_2 < uVar5)) ||
       ((param_2 <= uVar5 && (param_1 < (uint)lVar2)))) {
      iVar4 = iVar4 + -1;
    }
    uVar3 = 0;
  }
  if (cVar11 == '\x01') {
    bVar10 = iVar4 != 0;
    iVar4 = -iVar4;
    uVar3 = -(uint)bVar10 - uVar3;
  }
  return CONCAT44(uVar3,iVar4);
}



// WARNING: Removing unreachable block (ram,0x10019a58)
// WARNING: Removing unreachable block (ram,0x10019a66)

ulonglong FUN_10019a2e(void)

{
  double dVar1;
  ushort in_FPUControlWord;
  float in_XMM0_Da;
  ulonglong in_XMM0_Qb;
  int iVar2;
  ulonglong uVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  longlong lVar6;
  ulonglong uVar7;
  undefined1 auVar8 [16];
  
  if (((0x7f7fffff < (uint)ABS(in_XMM0_Da)) ||
      (dVar1 = (double)in_XMM0_Da, 9.223372036854776e+18 <= dVar1)) ||
     (dVar1 < -9.223372036854776e+18)) {
    FUN_10019bad(3,8);
    return 0x8000000000000000;
  }
  auVar4._0_8_ = ABS(dVar1);
  auVar4._8_8_ = in_XMM0_Qb & 0x7fffffffffffffff;
  if (((auVar4._0_8_ <= 1.1754943157898259e-38) && (auVar4._0_8_ != 0.0)) &&
     ((in_FPUControlWord & 0x10) == 0)) {
    FUN_10019bad(3,2);
    return 0x8000000000000000;
  }
  uVar3 = 0;
  if (auVar4._0_8_ != 0.0) {
    auVar5 = auVar4 & ZEXT816(0xfffffffffffff) | ZEXT816(0x10000000000000);
    lVar6 = SUB168(ZEXT416(0x433),0) - ((ulonglong)auVar4._0_8_ >> 0x34);
    uVar7 = auVar5._0_8_ >> lVar6;
    iVar2 = -(uint)(0x433 < (uint)((ulonglong)((longlong)dVar1 << 1) >> 0x35));
    uVar3 = CONCAT44(iVar2,iVar2);
    uVar3 = ~uVar3 & uVar7 |
            auVar5._0_8_ << ((ulonglong)auVar4._0_8_ >> 0x34) - SUB168(ZEXT416(0x433),0) & uVar3;
    uVar3 = ~-(ulonglong)(dVar1 == auVar4._0_8_) & -uVar3 |
            uVar3 & -(ulonglong)(dVar1 == auVar4._0_8_);
    if ((0 < (int)lVar6) &&
       (auVar8._0_8_ = uVar7 << lVar6,
       auVar8._8_8_ = (auVar5._8_8_ >> lVar6) << -(auVar4._8_8_ >> 0x34),
       SUB164(auVar5 ^ auVar8,0) != 0 || SUB164(auVar5 ^ auVar8,4) != 0)) {
      FUN_10019bad(3,0x10);
    }
  }
  return uVar3;
}



void __fastcall FUN_10019bad(undefined4 param_1,uint param_2)

{
  ushort in_FPUControlWord;
  undefined8 in_XMM0_Qa;
  
  if ((param_2 == 8) ||
     ((*(byte *)((int)&DAT_10020a88 + param_2 + 7) & (byte)in_FPUControlWord) == 0)) {
    FUN_10017e37(param_2,0,in_XMM0_Qa,(double)in_XMM0_Qa,(uint)in_FPUControlWord);
  }
  return;
}



// WARNING: Removing unreachable block (ram,0x10019a53)
// WARNING: Removing unreachable block (ram,0x10019c79)
// WARNING: Removing unreachable block (ram,0x10019a58)
// WARNING: Removing unreachable block (ram,0x10019a66)
// WARNING: Removing unreachable block (ram,0x10019a70)
// WARNING: Removing unreachable block (ram,0x10019a7a)
// WARNING: Removing unreachable block (ram,0x10019a8c)
// WARNING: Removing unreachable block (ram,0x10019a9f)
// WARNING: Removing unreachable block (ram,0x10019aad)
// WARNING: Removing unreachable block (ram,0x10019ab7)
// WARNING: Removing unreachable block (ram,0x10019ac7)

ulonglong FUN_10019c0f(void)

{
  int iVar1;
  undefined4 extraout_ECX;
  int extraout_ECX_00;
  undefined4 extraout_ECX_01;
  int extraout_ECX_02;
  int extraout_ECX_03;
  double in_XMM0_Qa;
  ulonglong in_XMM0_Qb;
  int iVar2;
  double dVar3;
  ulonglong uVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  double dVar7;
  longlong lVar8;
  ulonglong uVar9;
  undefined1 auVar10 [16];
  
  iVar1 = 5;
  dVar3 = 9.223372036854776e+18;
  if (((uint)((ulonglong)in_XMM0_Qa >> 0x20) & 0x7fffffff) < 0x7ff00000) {
    auVar5._0_8_ = ABS(in_XMM0_Qa);
    auVar5._8_8_ = in_XMM0_Qb & 0x7fffffffffffffff;
    if (3.4028235677973366e+38 < auVar5._0_8_) {
      FUN_10019bad(5,1);
      FUN_10019bad(extraout_ECX,0x10);
      iVar1 = extraout_ECX_00;
    }
    if (1.1754943157898259e-38 <= auVar5._0_8_) {
      dVar7 = in_XMM0_Qa;
      if ((iVar1 == 4) && (9.223372036854776e+18 <= in_XMM0_Qa)) {
        dVar7 = in_XMM0_Qa - 9.223372036854776e+18;
      }
      if ((int)((ulonglong)((longlong)dVar7 << 0x23) >> 0x20) != 0) {
        FUN_10019bad(iVar1,0x10);
        iVar1 = extraout_ECX_03;
      }
      if ((dVar3 <= in_XMM0_Qa) || (in_XMM0_Qa < -9.223372036854776e+18)) goto LAB_10019b9b;
    }
    else if (auVar5._0_8_ != 0.0) {
      FUN_10019bad(iVar1,2);
      FUN_10019bad(extraout_ECX_01,0x10);
      iVar1 = extraout_ECX_02;
    }
    uVar4 = 0;
    dVar3 = auVar5._0_8_;
    if (dVar3 != 0.0) {
      auVar6 = auVar5 & ZEXT816(0xfffffffffffff) | ZEXT816(0x10000000000000);
      lVar8 = SUB168(ZEXT416(0x433),0) - ((ulonglong)dVar3 >> 0x34);
      uVar9 = auVar6._0_8_ >> lVar8;
      iVar2 = -(uint)(0x433 < auVar5._4_4_ >> 0x14);
      uVar4 = CONCAT44(iVar2,iVar2);
      uVar4 = ~uVar4 & uVar9 |
              auVar6._0_8_ << ((ulonglong)dVar3 >> 0x34) - SUB168(ZEXT416(0x433),0) & uVar4;
      uVar4 = ~-(ulonglong)(in_XMM0_Qa == dVar3) & -uVar4 |
              uVar4 & -(ulonglong)(in_XMM0_Qa == dVar3);
      if ((0 < (int)lVar8) &&
         (auVar10._0_8_ = uVar9 << lVar8,
         auVar10._8_8_ = (auVar6._8_8_ >> lVar8) << -(auVar5._8_8_ >> 0x34),
         SUB164(auVar6 ^ auVar10,0) != 0 || SUB164(auVar6 ^ auVar10,4) != 0)) {
        FUN_10019bad(iVar1,0x10);
      }
    }
    return uVar4;
  }
LAB_10019b9b:
  FUN_10019bad(iVar1,8);
  return 0x8000000000000000;
}



void FUN_10019d60(void)

{
  return;
}



void __fastcall FUN_10019d90(void *param_1)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  ushort in_FPUControlWord;
  double dVar4;
  ulonglong uVar5;
  undefined1 in_XMM0 [16];
  double dVar6;
  undefined8 local_10;
  
  dVar4 = in_XMM0._0_8_;
  iVar3 = in_XMM0._0_4_;
  if (((MXCSR & 0x7f80) != 0x1f80) || ((in_FPUControlWord & 0x7f) != 0x7f)) {
    local_10 = CONCAT44(0x1001a027,(undefined4)local_10);
    FUN_100159ff(param_1,iVar3,in_XMM0._4_4_);
    return;
  }
  while( true ) {
    uVar5 = in_XMM0._0_8_;
    uVar1 = (uint)(ushort)(in_XMM0._6_2_ >> 4);
    dVar6 = (double)(uVar5 & 0xfffff80000000 | 0x3ff0000000000000);
    in_XMM0._8_8_ =
         ((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) - dVar6) *
         *(double *)
          (&UNK_1001ff78 +
          (SUB82((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) + 4398046511103.008,0) &
          0x7f0)) +
         (dVar6 * *(double *)
                   (&UNK_1001ff78 +
                   (SUB82((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) + 4398046511103.008
                          ,0) & 0x7f0)) - 0.43359375);
    uVar2 = uVar1 - 1;
    if (uVar2 < 0x7fe) {
      return;
    }
    local_10 = -(ulonglong)(dVar4 == 0.0);
    if ((short)local_10 != 0) break;
    if (uVar2 != 0xffffffff) {
      if (uVar2 < 0x7ff) {
        local_10 = 0xfffffffffffff;
        if ((double)((ulonglong)dVar4 & 0xfffffffffffff | 0x3ff0000000000000) == 1.0) {
          return;
        }
        iVar3 = 0x3e9;
      }
      else if (((uVar1 & 0x7ff) < 0x7ff) ||
              (iVar3 == 0 && ((ulonglong)dVar4 & 0xfffff00000000) == 0)) {
        local_10 = -0x8000000000000;
        iVar3 = 9;
      }
      else {
        iVar3 = 0x3e9;
      }
      goto LAB_10019fc4;
    }
    in_XMM0._0_8_ = dVar4 * 4503599627370496.0;
  }
  local_10 = -0x10000000000000;
  iVar3 = 8;
LAB_10019fc4:
  FUN_10017523((undefined8 *)&stack0xfffffff8,(undefined8 *)&stack0xfffffff8,&local_10,iVar3);
  return;
}



void __fastcall FUN_1001a040(void *param_1)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  ushort in_FPUControlWord;
  double dVar4;
  ulonglong uVar5;
  undefined1 in_XMM0 [16];
  double dVar6;
  undefined8 local_10;
  
  dVar4 = in_XMM0._0_8_;
  iVar3 = in_XMM0._0_4_;
  if (((MXCSR & 0x7f80) != 0x1f80) || ((in_FPUControlWord & 0x7f) != 0x7f)) {
    local_10 = CONCAT44(0x1001a2bf,(undefined4)local_10);
    FUN_1001a45f(param_1,iVar3,in_XMM0._4_4_);
    return;
  }
  while( true ) {
    uVar5 = in_XMM0._0_8_;
    uVar1 = (uint)(ushort)(in_XMM0._6_2_ >> 4);
    dVar6 = (double)(uVar5 & 0xfffffffe00000 | 0x3ff0000000000000);
    in_XMM0._8_8_ =
         ((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) - dVar6) *
         *(double *)
          (&UNK_10020d08 +
          (SUB82((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) + 4398046511103.0073,0) &
          0x7f0)) +
         (dVar6 * *(double *)
                   (&UNK_10020d08 +
                   (SUB82((double)(uVar5 & 0xfffffffffffff | 0x3ff0000000000000) +
                          4398046511103.0073,0) & 0x7f0)) - 1.0);
    uVar2 = uVar1 - 1;
    if (uVar2 < 0x7fe) {
      return;
    }
    local_10 = -(ulonglong)(dVar4 == 0.0);
    if ((short)local_10 != 0) break;
    if (uVar2 != 0xffffffff) {
      if (uVar2 < 0x7ff) {
        local_10 = 0xfffffffffffff;
        if ((double)((ulonglong)dVar4 & 0xfffffffffffff | 0x3ff0000000000000) == 1.0) {
          return;
        }
        iVar3 = 1000;
      }
      else if (((uVar1 & 0x7ff) < 0x7ff) ||
              (iVar3 == 0 && ((ulonglong)dVar4 & 0xfffff00000000) == 0)) {
        local_10 = -0x8000000000000;
        iVar3 = 3;
      }
      else {
        iVar3 = 1000;
      }
      goto LAB_1001a25c;
    }
    in_XMM0._0_8_ = dVar4 * 4503599627370496.0;
  }
  local_10 = -0x10000000000000;
  iVar3 = 2;
LAB_1001a25c:
  FUN_10017523((undefined8 *)&stack0xfffffff8,(undefined8 *)&stack0xfffffff8,&local_10,iVar3);
  return;
}



// WARNING: Globals starting with '_' overlap smaller symbols at the same address

float10 __cdecl FUN_1001a2d0(double param_1)

{
  uint uVar1;
  int iVar2;
  ushort in_FPUControlWord;
  float10 fVar3;
  double dVar4;
  ulonglong uVar5;
  uint uVar6;
  
  uVar6 = (uint)((ulonglong)param_1 >> 0x20);
  if ((DAT_10024248 == 0) || ((MXCSR & 0x7f80) != 0x1f80 || (in_FPUControlWord & 0x7f) != 0x7f)) {
    uVar1 = FUN_10017ab4();
    if ((param_1._6_2_ & 0x7ff0) == 0x7ff0) {
      iVar2 = FUN_100185cd(SUB84(param_1,0),uVar6);
      if (iVar2 - 1U < 3) {
        FUN_10017ab4();
        return (float10)param_1;
      }
      dVar4 = param_1 + 1.0;
      uVar6 = 8;
    }
    else {
      fVar3 = FUN_10017ded(param_1);
      if (((float10)param_1 == fVar3) || ((uVar1 & 0x20) != 0)) {
        FUN_10017ab4();
        return (float10)(double)fVar3;
      }
      dVar4 = (double)fVar3;
      uVar6 = 0x10;
    }
    fVar3 = (float10)FUN_10017e37(uVar6,0xb,param_1,dVar4,uVar1);
                    // WARNING: Read-only address (ram,0x10020cd0) is written
    return fVar3;
  }
  uVar1 = uVar6 >> 0x14;
  uVar5 = (ulonglong)(0x433 - (uVar6 >> 0x14 & 0x7ff));
  if ((uVar1 & 0x800) == 0) {
    if (uVar1 < 0x3ff) {
      return (float10)0;
    }
    if (uVar1 < 0x433) {
      return (float10)(double)(((ulonglong)param_1 >> uVar5) << uVar5);
    }
  }
  else {
    dVar4 = (double)(((ulonglong)param_1 >> uVar5) << uVar5);
    if (!NAN(param_1)) {
      if (uVar1 < 0xbff) {
        return (float10)(double)((-(ulonglong)(param_1 < -0.0) | (ulonglong)DAT_10020cd0) &
                                0xbff0000000000000);
      }
      if (uVar1 < 0xc33) {
        return (float10)(dVar4 - (double)(-(ulonglong)(param_1 < dVar4) & 0x3ff0000000000000));
      }
    }
  }
  return (float10)param_1;
}



uint __thiscall FUN_1001a45f(void *this,int param_1,uint param_2)

{
  uint uVar1;
  uint uVar2;
  uint extraout_EAX;
  undefined1 in_ZF;
  ushort in_FPUControlWord;
  undefined4 unaff_retaddr;
  
  uVar2 = FUN_10017385(this,(int)&param_1);
  if ((bool)in_ZF) {
    if (((uVar2 & 0xfffff) != 0) || (param_1 != 0)) {
      uVar2 = FUN_1001736c();
      goto LAB_1001a501;
    }
    uVar1 = 0;
  }
  else {
    uVar1 = param_2;
    uVar2 = param_2;
    if ((((param_2 & 0x7ff00000) == 0) && ((param_2 & 0xfffff) == 0)) && (param_1 == 0)) {
      uVar2 = 2;
      goto LAB_1001a501;
    }
  }
  if ((uVar2 & 0x80000000) == 0) {
    if (DAT_10024214 != 0) {
      return uVar1;
    }
    uVar2 = FUN_100173eb(&DAT_10020cf0,0x1a,unaff_retaddr,param_1,param_2);
    return uVar2;
  }
  uVar2 = 1;
LAB_1001a501:
  if (DAT_10024214 != 0) {
    return uVar2;
  }
  FUN_100174e7(&DAT_10020cf0,0x1a,in_FPUControlWord,unaff_retaddr,param_1,param_2);
  return extraout_EAX;
}



void FUN_1001a5e0(void)

{
  float10 in_ST0;
  
  FUN_1001a5fe((double)in_ST0);
  return;
}



float10 __cdecl FUN_1001a5fe(double param_1)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  ulonglong uVar6;
  double dVar7;
  undefined1 in_XMM0 [16];
  double dVar8;
  double dVar9;
  double dVar10;
  double dVar11;
  double local_c;
  
  iVar4 = 0;
  while( true ) {
    uVar6 = in_XMM0._0_8_;
    uVar2 = (uint)(ushort)(in_XMM0._6_2_ >> 4);
    dVar7 = (double)(uVar6 & 0xfffffffffffff | 0x3ff0000000000000);
    uVar1 = SUB82(dVar7 + 4398046511103.0073,0) & 0x7f0;
    dVar9 = (double)(uVar6 & 0xfffffffe00000 | 0x3ff0000000000000);
    dVar11 = (double)(uVar6 & 0xfffffffe00000 | 0x3ff0000000000000);
    dVar10 = dVar9 * *(double *)(&DAT_10020d00 + uVar1) - 1.0;
    dVar7 = (dVar7 - dVar9) * *(double *)(&DAT_10020d00 + uVar1);
    dVar8 = ((double)(uVar6 & 0xfffffffffffff | 0x3ff0000000000000) - dVar11) *
            *(double *)(&UNK_10020d08 + uVar1);
    dVar9 = dVar7 + dVar10;
    in_XMM0._8_8_ = dVar8 + (dVar11 * *(double *)(&UNK_10020d08 + uVar1) - 1.0);
    uVar3 = uVar2 - 1;
    if (uVar3 < 0x7fe) {
      iVar4 = (uVar2 - 0x3ff) + iVar4;
      dVar11 = (double)iVar4;
      iVar5 = 0;
      if (uVar1 + iVar4 * 0x400 == 0) {
        iVar5 = 0x10;
      }
      return (float10)(((dVar9 * 0.1428709072311373 + -0.1666800146149218) * dVar9 +
                       0.1999999994995557) * dVar9 * dVar9 * dVar9 * dVar9 * dVar9 +
                       ((in_XMM0._8_8_ * -0.24999999959276006 + 0.33333333333333787) * in_XMM0._8_8_
                       + -0.5000000000000031) * in_XMM0._8_8_ * in_XMM0._8_8_ +
                       *(double *)(&UNK_10021118 + uVar1) + dVar11 * 5.497923018708371e-14 +
                       (double)((ulonglong)dVar8 & *(ulonglong *)(&UNK_10021568 + iVar5)) +
                      *(double *)(&DAT_10021110 + uVar1) + dVar10 + dVar11 * 0.6931471805598903 +
                      (double)((ulonglong)dVar7 & *(ulonglong *)(&DAT_10021560 + iVar5)));
    }
    local_c = (double)-(ulonglong)(param_1 == 0.0);
    if (SUB82(local_c,0) != 0) break;
    if (uVar3 != 0xffffffff) {
      if (uVar3 < 0x7ff) {
        local_c = 2.225073858507201e-308;
        if ((double)((ulonglong)param_1 & 0xfffffffffffff | 0x3ff0000000000000) == 1.0) {
          return (float10)INFINITY;
        }
        iVar4 = 1000;
      }
      else if (((uVar2 & 0x7ff) < 0x7ff) ||
              (SUB84(param_1,0) == 0 && ((ulonglong)param_1 & 0xfffff00000000) == 0)) {
        local_c = -NAN;
        iVar4 = 3;
      }
      else {
        iVar4 = 1000;
      }
      goto LAB_1001a7f2;
    }
    in_XMM0._0_8_ = param_1 * 4503599627370496.0;
    iVar4 = -0x34;
  }
  local_c = -INFINITY;
  iVar4 = 2;
LAB_1001a7f2:
  FUN_10017523(&param_1,&param_1,&local_c,iVar4);
  return (float10)local_c;
}


