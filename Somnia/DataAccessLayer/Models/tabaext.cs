using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella estensioni anagr.
/// </summary>
[PrimaryKey("codditt", "tb_tipork")]
[Table("tabaext")]
public partial class tabaext
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipor C=clienti F=fornitori D=destinaz. L=leads E =dest. div forn. M=matricole U=ubicazioni A=articoli
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipork { get; set; } = null!;

    /// <summary>
    /// descr Tipo (1 char)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_tipo1 { get; set; }

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_tipo2 { get; set; }

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_tipo3 { get; set; }

    /// <summary>
    /// descr Descr. 1 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr1 { get; set; }

    /// <summary>
    /// Descr. 2 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr2 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr3 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr4 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr5 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr6 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr7 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr8 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr9 { get; set; }

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descr10 { get; set; }

    /// <summary>
    /// Descr. estesa 1 (255)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desext1 { get; set; }

    /// <summary>
    /// Descr. estesa 2 (255)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desext2 { get; set; }

    /// <summary>
    /// Descr. estesa 3 (255)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desext3 { get; set; }

    /// <summary>
    /// Memo 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_memo1 { get; set; }

    /// <summary>
    /// Memo 2
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_memo2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_data1 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_data2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_data3 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_data4 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_data5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num1 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num2 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num3 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num4 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num6 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num7 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num8 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num9 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_num10 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check1 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check2 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check3 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check4 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check5 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check6 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check7 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check8 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check9 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_check10 { get; set; }

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L (10 valori max)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_combo1 { get; set; }

    /// <summary>
    /// Tipo (1 char) valore A B C D E (5 val max)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_combo2 { get; set; }

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L M N O P Q R S T U V (20 valori max)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_combo3 { get; set; }

    /// <summary>
    /// descr help Tipo (1 char)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_helptipo1 { get; set; }

    /// <summary>
    /// descr help Tipo (1 char)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_helptipo2 { get; set; }

    /// <summary>
    /// descr help Tipo (1 char)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_helptipo3 { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_A { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_B { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_C { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_D { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_E { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_F { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_G { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_H { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_I { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom1_L { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom2_A { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom2_B { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom2_C { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom2_D { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom2_E { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_A { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_B { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_C { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_D { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_E { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_F { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_G { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_H { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_I { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_L { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_M { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_N { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_O { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_P { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_Q { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_R { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_S { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_T { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_U { get; set; }

    /// <summary>
    /// combo 1 descr  valore A
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_helpcom3_V { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab1 { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab2 { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab3 { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab4 { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab5 { get; set; }

    /// <summary>
    /// descr tab 1
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_destab6 { get; set; }
}
