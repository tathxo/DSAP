from pathlib import Path

def check_hash(path: Path | str, hash: str) -> bool:
  from hashlib import md5

  with open(path, "rb") as f:
    file_hash = md5(f.read()).hexdigest()
  return file_hash == hash

def create_patch(*args: list[str]) -> None:
  my_path = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\DARK SOULS REMASTERED"
  #
  # patched_file = Path(my_path).joinpath('menu', 'menu_0.tpf.dcx')
  # vanilla_file = Path(my_path).joinpath('menu', 'menu_0.tpf.dcx.bak')
  # result_file = Path(my_path).joinpath('menu', 'menu_0.tpf.dcx.apdsr')

  patched_file = Path(my_path).joinpath('sfx', 'FRPG_SfxBnd_CommonEffects.ffxbnd.dcx')
  vanilla_file = Path(my_path).joinpath('sfx', 'FRPG_SfxBnd_CommonEffects.ffxbnd.dcx.bak')
  result_file = Path(my_path).joinpath('sfx', 'FRPG_SfxBnd_CommonEffects.ffxbnd.dcx.apdsr')

  import bsdiff4
  from hashlib import md5

  with open(vanilla_file, "rb") as f:
    file_hash = md5(f.read()).hexdigest()
  print("vanilla md5=" + file_hash)

  with open(patched_file, "rb") as f:
    file_hash = md5(f.read()).hexdigest()
  print("patched md5=" + file_hash)

  bsdiff4.file_diff(vanilla_file, patched_file, result_file)

  print("Dark Souls Remastered patch created successfully!")
# #

create_patch()
