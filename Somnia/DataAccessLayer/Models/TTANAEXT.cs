using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ax_conto", "ax_coddest", "ax_codlead", "ax_tipork", "ax_codart", "ax_matric", "ax_codleaddest")]
[Table("TTANAEXT")]
public partial class TTANAEXT
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int ax_conto { get; set; }

    /// <summary>
    /// cod. dest = 0 , allora anagra else destdiv
    /// </summary>
    [Key]
    public int ax_coddest { get; set; }

    /// <summary>
    /// cod. lead (se cliente, 0, else ...)
    /// </summary>
    [Key]
    public int ax_codlead { get; set; }

    /// <summary>
    /// Tipo rk C=clienti F=fornitori D=dest. div. L=lead E= dest. fornitori
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipork { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo3 { get; set; } = null!;

    /// <summary>
    /// Descr. 1 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr1 { get; set; } = null!;

    /// <summary>
    /// Descr. 2 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr2 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr3 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr4 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr5 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr6 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr7 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr8 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr9 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr10 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 1 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext1 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 2 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext2 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 3 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext3 { get; set; } = null!;

    /// <summary>
    /// Memo 1
    /// </summary>
    [Unicode(false)]
    public string? ax_memo1 { get; set; }

    /// <summary>
    /// Memo 2
    /// </summary>
    [Unicode(false)]
    public string? ax_memo2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data1 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data3 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data4 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num1 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num2 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num3 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num4 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num6 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num7 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num8 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num9 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num10 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check1 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check2 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check3 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check4 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check5 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check6 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check7 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check8 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check9 { get; set; } = null!;

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check10 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L (10 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E (5 val max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L M N O P Q R S T U V (20 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo3 { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ax_opnome { get; set; }

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ax_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string ax_matric { get; set; } = null!;

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    [Key]
    public int ax_codleaddest { get; set; }
}
