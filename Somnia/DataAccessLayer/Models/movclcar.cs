using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "cc_progr")]
[Table("movclcar")]
[Index("codditt", "cc_tipork", "cc_anno", "cc_serie", "cc_numdoc", "cc_riga", Name = "movclcar_key0")]
[Index("codditt", "cc_conto", "cc_codart", "cc_fase", "cc_codmaga", "cc_flevas", Name = "movclcar_key1")]
public partial class movclcar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int cc_progr { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int cc_conto { get; set; }

    /// <summary>
    /// Cod. articolo caricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string cc_codart { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short cc_fase { get; set; }

    /// <summary>
    /// Tipo documento carico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_tipork { get; set; } = null!;

    /// <summary>
    /// Anno documento carico
    /// </summary>
    public short cc_anno { get; set; }

    /// <summary>
    /// Serie documento carico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string cc_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento carico
    /// </summary>
    public int cc_numdoc { get; set; }

    /// <summary>
    /// Riga documento carico
    /// </summary>
    public int cc_riga { get; set; }

    /// <summary>
    /// Quant. caricate
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_quant { get; set; }

    /// <summary>
    /// Flag evaso totalmente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_flevas { get; set; } = null!;

    /// <summary>
    /// Flag giacenza iniziale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_giacini { get; set; } = null!;

    /// <summary>
    /// Data carico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cc_datcar { get; set; }

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short cc_codmaga { get; set; }
}
