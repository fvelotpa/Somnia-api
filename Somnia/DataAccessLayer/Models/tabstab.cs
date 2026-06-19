using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stabilimenti
/// </summary>
[PrimaryKey("tb_codstab", "codditt")]
[Table("tabstab")]
[Index("tb_contocorrinc", Name = "tabstab_tm_conto")]
public partial class tabstab
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento
    /// </summary>
    [Key]
    public int tb_codstab { get; set; }

    /// <summary>
    /// Descrizione stabilimento
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstab { get; set; }

    /// <summary>
    /// terzisti  S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_terzisti { get; set; } = null!;

    /// <summary>
    /// Cod. dimensione ca &apos; new 16/2011
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }

    /// <summary>
    /// Tipo stab : S=stabilimento F=filiale N=negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipostab { get; set; } = null!;

    /// <summary>
    /// Tipo approvvigionamento : F=ordine fornitore T=impegno trasferimento E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoappr { get; set; } = null!;

    /// <summary>
    /// Codice conto per contabilizzazione corrispettivi / ric. fiscali totalmente incassati
    /// </summary>
    public int tb_contocorrinc { get; set; }

    /// <summary>
    /// Serie di default per Negozio (Usata solo da RETAIL2)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_seriedef { get; set; } = null!;

    /// <summary>
    /// Codice conto cliente privato generico
    /// </summary>
    public int tb_cliepriv { get; set; }

    /// <summary>
    /// Codice conto cliente per trasferimenti
    /// </summary>
    public int tb_clietrasf { get; set; }

    /// <summary>
    /// Magazzino interno transito
    /// </summary>
    public short tb_maginttrans { get; set; }

    /// <summary>
    /// Data ultima elab. MRP
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtulmrp { get; set; }

    /// <summary>
    /// Destinazione ditta (anazul)
    /// </summary>
    public int tb_coddest { get; set; }
}
