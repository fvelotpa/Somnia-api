using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata configuratore (CP2)
/// </summary>
[PrimaryKey("ac_codart", "codditt")]
[Table("artconf")]
public partial class artconf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo (neutro)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ac_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Formula per generaz. codice PF/SL/MP configurato  (solo per art. neutri) -&gt; da CONFPROC
    /// </summary>
    public int ac_formgencod { get; set; }

    /// <summary>
    /// Cod. Formula per generaz. descrizione PF/SL/MP configurato (solo per art. neutri) -&gt; da CONFPROC
    /// </summary>
    public int ac_formgendes { get; set; }

    /// <summary>
    /// Data ultimo aggiorn. (per concorrenza)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_ultagg { get; set; }

    /// <summary>
    /// Ultimo utente che ha acceduto in ins/modific sul config.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ac_opnome { get; set; } = null!;

    /// <summary>
    /// Cod. Funzione per validazione configurazione (rest. True/False) -&gt; da CONFPROC
    /// </summary>
    public int ac_fvalconf { get; set; }

    /// <summary>
    /// tipo insieme : le caselle sotto sono : A=alternative 1 obblig. F=alternative nessuna obblig (facoltat) O=obbligatori uno o più (dipende dal flag sotto...)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_insobbcas { get; set; } = null!;

    /// <summary>
    /// cod ident. insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ac_codcas { get; set; }

    /// <summary>
    /// Cod. Funzione per validazione/inizializzazione  iniziale configurazione (rest. True/False) -&gt; da CONFPROC
    /// </summary>
    public int ac_fvalini { get; set; }

    /// <summary>
    /// Cod. Funzione post-creazione articolo configurato (rest. True/False) -&gt; da CONFPROC
    /// </summary>
    public int ac_fpostcreaz { get; set; }

    /// <summary>
    /// Usa script VB NET (=S) o VB6 (=N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_scriptnet { get; set; } = null!;

    /// <summary>
    /// Cod. Funzione per validazione/inizializzazione  iniziale modifica configurazione (rest. True/False) -&gt; da CONFPROC
    /// </summary>
    public int ac_fvalinim { get; set; }

    [InverseProperty("artconf")]
    public virtual ICollection<casellx> casellxes { get; set; } = new List<casellx>();
}
