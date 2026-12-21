from pathlib import Path
import xml.etree.ElementTree as ET

def generate_ffx(r: int, g: int, b: int, target: str) -> None:
  my_path = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\DARK SOULS REMASTERED\\sfx\\FRPG_SfxBnd_CommonEffects-ffxbnd-dcx\\Sfx\\OutputData\\Main\\Effect_x64"

  original_file = Path(my_path).joinpath('f0099001.ffx.xml')
  target_file = Path(my_path).joinpath("f00" + target + ".ffx.xml")

  root = ET.parse(original_file)
  # Red
  for node in root.findall(".//Color1R"):
    node.attrib["Value"] = str(r / 255)
  for node in root.findall(".//Color2R[@Value]"):
    node.attrib["Value"] = str(r / 255)
  for node in root.findall(".//Color2R/Ticks/FloatTick"):
    node.attrib["Value"] = str(r / 255)

  for node in root.findall(".//DS1R_ColorModR[@Value]"):
    node.attrib["Value"] = str(r / 255)
  # for node in root.findall(".//DS1R_ColorModR/Ticks/FloatTick"):
  #   node.attrib["Value"] = str(r / 255)

  # Green
  for node in root.findall(".//Color1G"):
    node.attrib["Value"] = str(g / 255)
  for node in root.findall(".//Color2G[@Value]"):
    node.attrib["Value"] = str(g / 255)
  for node in root.findall(".//Color2G/Ticks/FloatTick"):
    node.attrib["Value"] = str(g / 255)

  for node in root.findall(".//DS1R_ColorModG[@Value]"):
    node.attrib["Value"] = str(g / 255)
  # for node in root.findall(".//DS1R_ColorModG/Ticks/FloatTick"):
  #   node.attrib["Value"] = str(g / 255)

  # Blue
  for node in root.findall(".//Color1B"):
    node.attrib["Value"] = str(b / 255)
  for node in root.findall(".//Color2B[@Value]"):
    node.attrib["Value"] = str(b / 255)
  for node in root.findall(".//Color2B/Ticks/FloatTick"):
    node.attrib["Value"] = str(b / 255)

  for node in root.findall(".//DS1R_ColorModB[@Value]"):
    node.attrib["Value"] = str(b / 255)
  # for node in root.findall(".//DS1R_ColorModB/Ticks/FloatTick"):
  #   node.attrib["Value"] = str(b / 255)

  # meta
  for node in root.findall(".//filename"):
    node.text = "f00" + target + ".ffx" # f0099001.ffx
  for node in root.findall(".//RootFXNode/EffectID"):
    node.text = target # 99001

  root.write(target_file)

  print("file written:" + target)
# #

generate_ffx(0x00, 0xee, 0xee, '99006') # filler (cyan)
generate_ffx(0x6D, 0x8B, 0xE8, '99007') # useful (slateblue)
generate_ffx(0xAF, 0x99, 0xEF, '99008') # prog (plum)
# generate_ffx(0xFA, 0x80, 0x72, '99007') # trap (salmon) -> comment out; use prog instead
