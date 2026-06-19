using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottoconti di C.A.
/// </summary>
[PrimaryKey("ac_conto", "codditt")]
[Table("anagca")]
[Index("ac_descr1", "ac_tipo", Name = "anagca_i106_1")]
public partial class anagca
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int ac_conto { get; set; }

    /// <summary>
    /// Tipo conto (S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_tipo { get; set; } = null!;

    /// <summary>
    /// Descrizione 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_descr1 { get; set; } = null!;

    /// <summary>
    /// Descrizione 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ac_descr2 { get; set; }

    public int ac_controp { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_ultagg { get; set; }

    public short ac_valuta { get; set; }

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dtaper { get; set; }

    /// <summary>
    /// Gestione Contab. analitica (a centro, a centro/commessa, ecc)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flci { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ac_unmis { get; set; }

    /// <summary>
    /// Accettazione data/periodo compet. (S=periodo comp. , D=data comp. N=nessuno)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_accperi { get; set; } = null!;

    /// <summary>
    /// Codice Mastro di CA
    /// </summary>
    public int ac_codmaca { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? ac_note { get; set; }

    /// <summary>
    /// cod. p.dei conti di CA &apos;-------- da qui net 2011
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ac_codpcca { get; set; }

    /// <summary>
    /// E&apos; un conto di collegamento? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_iscontocoll { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di centro ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richcena { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di comemssa?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richcomm { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di linea ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richcfam { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di divisione ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richdivi { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di stabilim/fil/negozio ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richstab { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di articolo/fase ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richarti { get; set; } = null!;

    /// <summary>
    /// Rich. obbl. indicazione di cliente ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_richcli { get; set; } = null!;

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ac_datini { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ac_datfin { get; set; }
}
