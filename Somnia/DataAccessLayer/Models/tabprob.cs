using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella problemi / soluzioni (CAS)
/// </summary>
[PrimaryKey("tb_codprob", "codditt")]
[Table("tabprob")]
public partial class tabprob
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice problema (long)
    /// </summary>
    [Key]
    public int tb_codprob { get; set; }

    /// <summary>
    /// Descrizione breve del problema/ articolo
    /// </summary>
    [Unicode(false)]
    public string tb_desprob { get; set; } = null!;

    /// <summary>
    /// data pubblicazione articolo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datpubb { get; set; }

    /// <summary>
    /// num. revisione articolo (1 default)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_vers { get; set; }

    /// <summary>
    /// Descrizione causa (sintomi)
    /// </summary>
    [Unicode(false)]
    public string? tb_causa { get; set; }

    /// <summary>
    /// descrizione soluzione
    /// </summary>
    [Unicode(false)]
    public string? tb_soluz { get; set; }

    /// <summary>
    /// riferimento 1 (-&gt; tabprob)
    /// </summary>
    public int tb_ref1 { get; set; }

    /// <summary>
    /// riferimento 2
    /// </summary>
    public int tb_ref2 { get; set; }

    /// <summary>
    /// riferimento 3
    /// </summary>
    public int tb_ref3 { get; set; }

    /// <summary>
    /// riferimento 4
    /// </summary>
    public int tb_ref4 { get; set; }

    /// <summary>
    /// Staus B=bozza P=pubblicato, O=obsoleto, R=privato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_status { get; set; } = null!;

    /// <summary>
    /// Siga / nome utente Redattore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_redatt { get; set; }

    /// <summary>
    /// tipo articolo/problema (es: BUG, FIX, INFO, FAQ ) in futuro tabella
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipart { get; set; } = null!;

    /// <summary>
    /// Prodotto (es. Business) (potrebbe essere un articolo ma non obbliagtorio)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_prodotto { get; set; } = null!;

    /// <summary>
    /// versione/versioni  prodotto , stringa (es 11.0)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_versp { get; set; } = null!;

    /// <summary>
    /// sottoversione prodotto (es. n. service release per Business)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_subvers { get; set; } = null!;

    /// <summary>
    /// area applicativa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_areaapp { get; set; } = null!;

    /// <summary>
    /// Modulo del prodotto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_modulo { get; set; } = null!;

    /// <summary>
    /// nome componente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_compon { get; set; } = null!;
}
