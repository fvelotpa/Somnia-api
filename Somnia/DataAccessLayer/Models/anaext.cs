using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Estensioni anagrafiche (anagra, destdiv, lead)
/// </summary>
[PrimaryKey("codditt", "ax_conto", "ax_coddest", "ax_codlead", "ax_tipork", "ax_codart", "ax_matric", "ax_codleaddest")]
[Table("anaext")]
public partial class anaext
{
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
    /// cod. dest = 0 , allora anagra else destdiv (se ubicazioni, è il magazzino)
    /// </summary>
    [Key]
    public int ax_coddest { get; set; }

    /// <summary>
    /// cod. lead (se cliente, 0, else ...)
    /// </summary>
    [Key]
    public int ax_codlead { get; set; }

    /// <summary>
    /// Tipo rk C=clienti F=fornitori D=dest. div. Clienti  L=lead E=dest. div. fornit , M=matricole, U=ubicaz, A=articoli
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
    /// Descr. 4 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr4 { get; set; } = null!;

    /// <summary>
    /// Descr. 5 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr5 { get; set; } = null!;

    /// <summary>
    /// Descr. 6 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr6 { get; set; } = null!;

    /// <summary>
    /// Descr. 7 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr7 { get; set; } = null!;

    /// <summary>
    /// Descr. 8 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr8 { get; set; } = null!;

    /// <summary>
    /// Descr. 9 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr9 { get; set; } = null!;

    /// <summary>
    /// Descr. 10 (30)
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
    /// Data 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data2 { get; set; }

    /// <summary>
    /// Data 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data3 { get; set; }

    /// <summary>
    /// Data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data4 { get; set; }

    /// <summary>
    /// Data 5
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num1 { get; set; }

    /// <summary>
    /// Numerico 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num2 { get; set; }

    /// <summary>
    /// Numerico 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num3 { get; set; }

    /// <summary>
    /// Numerico 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num4 { get; set; }

    /// <summary>
    /// Numerico 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num5 { get; set; }

    /// <summary>
    /// Numerico 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num6 { get; set; }

    /// <summary>
    /// Numerico 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num7 { get; set; }

    /// <summary>
    /// Numerico 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num8 { get; set; }

    /// <summary>
    /// Numerico 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num9 { get; set; }

    /// <summary>
    /// Numerico 10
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
    /// check S/N 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check2 { get; set; } = null!;

    /// <summary>
    /// check S/N 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check3 { get; set; } = null!;

    /// <summary>
    /// check S/N 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check4 { get; set; } = null!;

    /// <summary>
    /// check S/N 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check5 { get; set; } = null!;

    /// <summary>
    /// check S/N 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check6 { get; set; } = null!;

    /// <summary>
    /// check S/N 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check7 { get; set; } = null!;

    /// <summary>
    /// check S/N 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check8 { get; set; } = null!;

    /// <summary>
    /// check S/N 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check9 { get; set; } = null!;

    /// <summary>
    /// check S/N 10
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
    /// cod articolo del prodotto (se ubicazioni, è l&apos;id dell&apos;ubicazione)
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
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo4 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo5 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo6 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo7 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo8 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo9 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_tipo10 { get; set; } = null!;

    /// <summary>
    /// Descr. 11 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr11 { get; set; } = null!;

    /// <summary>
    /// Descr. 12 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr12 { get; set; } = null!;

    /// <summary>
    /// Descr. 13 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr13 { get; set; } = null!;

    /// <summary>
    /// Descr. 14 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr14 { get; set; } = null!;

    /// <summary>
    /// Descr. 15 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr15 { get; set; } = null!;

    /// <summary>
    /// Descr. 16 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr16 { get; set; } = null!;

    /// <summary>
    /// Descr. 17 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr17 { get; set; } = null!;

    /// <summary>
    /// Descr. 18 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr18 { get; set; } = null!;

    /// <summary>
    /// Descr. 19 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr19 { get; set; } = null!;

    /// <summary>
    /// Descr. 20 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ax_descr20 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 4 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext4 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 5 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext5 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 6 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext6 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 7 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext7 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 8 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext8 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 9 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext9 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 10 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ax_desext10 { get; set; } = null!;

    /// <summary>
    /// Memo 4
    /// </summary>
    [Unicode(false)]
    public string? ax_memo4 { get; set; }

    /// <summary>
    /// Memo 5
    /// </summary>
    [Unicode(false)]
    public string? ax_memo5 { get; set; }

    /// <summary>
    /// Memo 6
    /// </summary>
    [Unicode(false)]
    public string? ax_memo6 { get; set; }

    /// <summary>
    /// Memo 7
    /// </summary>
    [Unicode(false)]
    public string? ax_memo7 { get; set; }

    /// <summary>
    /// Memo 8
    /// </summary>
    [Unicode(false)]
    public string? ax_memo8 { get; set; }

    /// <summary>
    /// Memo 9
    /// </summary>
    [Unicode(false)]
    public string? ax_memo9 { get; set; }

    /// <summary>
    /// Memo 10
    /// </summary>
    [Unicode(false)]
    public string? ax_memo10 { get; set; }

    /// <summary>
    /// Data 6
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data6 { get; set; }

    /// <summary>
    /// Data 7
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data7 { get; set; }

    /// <summary>
    /// Data 8
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data8 { get; set; }

    /// <summary>
    /// Data 9
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data9 { get; set; }

    /// <summary>
    /// Data 10
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data10 { get; set; }

    /// <summary>
    /// Data 11
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data11 { get; set; }

    /// <summary>
    /// Data 12
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data12 { get; set; }

    /// <summary>
    /// Data 13
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data13 { get; set; }

    /// <summary>
    /// Data 14
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data14 { get; set; }

    /// <summary>
    /// Data 15
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data15 { get; set; }

    /// <summary>
    /// Data 16
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data16 { get; set; }

    /// <summary>
    /// Data 17
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data17 { get; set; }

    /// <summary>
    /// Data 18
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data18 { get; set; }

    /// <summary>
    /// Data 19
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data19 { get; set; }

    /// <summary>
    /// Data 20
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_data20 { get; set; }

    /// <summary>
    /// Numerico 11
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num11 { get; set; }

    /// <summary>
    /// Numerico 12
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num12 { get; set; }

    /// <summary>
    /// Numerico 13
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num13 { get; set; }

    /// <summary>
    /// Numerico 14
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num14 { get; set; }

    /// <summary>
    /// Numerico 15
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num15 { get; set; }

    /// <summary>
    /// Numerico 16
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num16 { get; set; }

    /// <summary>
    /// Numerico 17
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num17 { get; set; }

    /// <summary>
    /// Numerico 18
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num18 { get; set; }

    /// <summary>
    /// Numerico 19
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num19 { get; set; }

    /// <summary>
    /// Numerico 20
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ax_num20 { get; set; }

    /// <summary>
    /// check S/N 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check11 { get; set; } = null!;

    /// <summary>
    /// check S/N 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check12 { get; set; } = null!;

    /// <summary>
    /// check S/N 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check13 { get; set; } = null!;

    /// <summary>
    /// check S/N 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check14 { get; set; } = null!;

    /// <summary>
    /// check S/N 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check15 { get; set; } = null!;

    /// <summary>
    /// check S/N 16
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check16 { get; set; } = null!;

    /// <summary>
    /// check S/N 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check17 { get; set; } = null!;

    /// <summary>
    /// check S/N 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check18 { get; set; } = null!;

    /// <summary>
    /// check S/N 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check19 { get; set; } = null!;

    /// <summary>
    /// check S/N 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_check20 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo4 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo5 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo6 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo7 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo8 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo9 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo10 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo11 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo12 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo13 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo14 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo15 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 16
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo16 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo17 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo18 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo19 { get; set; } = null!;

    /// <summary>
    /// Combo (1 char) 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ax_combo20 { get; set; } = null!;

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    [Key]
    public int ax_codleaddest { get; set; }
}
