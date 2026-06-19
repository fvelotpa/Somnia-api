using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "st_progr", "codditt")]
[Table("TTCNSTDA")]
public partial class TTCNSTDum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progressivo automatico
    /// </summary>
    [Key]
    public int st_progr { get; set; }

    /// <summary>
    /// Tipo Documento (fattura)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_tipork { get; set; } = null!;

    /// <summary>
    /// Anno (fattura)
    /// </summary>
    public short st_anno { get; set; }

    /// <summary>
    /// Serie documento (fattura)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string st_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento (fattura)
    /// </summary>
    public int st_numdoc { get; set; }

    /// <summary>
    /// Tipo Documento (fattura)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_tiporkbol { get; set; } = null!;

    /// <summary>
    /// Anno bolla
    /// </summary>
    public short st_annobol { get; set; }

    /// <summary>
    /// Serie documento bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string st_seriebol { get; set; } = null!;

    /// <summary>
    /// Numero documento bolla
    /// </summary>
    public int st_numdocbol { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int st_riga { get; set; }

    /// <summary>
    /// Riga mat
    /// </summary>
    public short st_rigaa { get; set; }

    /// <summary>
    /// cod. articolo materiale conai
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string st_codart { get; set; } = null!;

    /// <summary>
    /// quantita&apos; (in ump)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_quant { get; set; }

    /// <summary>
    /// contributo unitario conai
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal st_prezzo { get; set; }

    /// <summary>
    /// contributo unitario conai in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal st_prezval { get; set; }

    /// <summary>
    /// % esenz. conai (da anagra)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_perescon { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? st_note { get; set; }

    /// <summary>
    /// moltipl. prz/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_perqta { get; set; }

    /// <summary>
    /// Composizione:&apos; &apos;=primari, S=secondari, T=terziari&quot;, che può assumere i valori blank=primario, S=secondario, T=terziario;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_composiz { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_quant2 { get; set; }
}
