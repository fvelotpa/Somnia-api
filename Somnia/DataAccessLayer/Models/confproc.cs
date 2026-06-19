using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testi delle procedure
/// </summary>
[PrimaryKey("codditt", "pr_codice")]
[Table("confproc")]
public partial class confproc
{
    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. procedura
    /// </summary>
    [Key]
    public int pr_codice { get; set; }

    /// <summary>
    /// 1=det. cod. art. conf. 2=det. descr. art. conf. 3=stab. valid. conf. 4=stab. valid. scelta conf. &apos;G&apos;=det. tempo lavoraz. cicli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pr_context { get; set; } = null!;

    /// <summary>
    /// Nome procedura
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pr_nome { get; set; }

    /// <summary>
    /// Descrizione procedura
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? pr_descr { get; set; }

    /// <summary>
    /// Tipo procedura: F=Funzione semplice VBScript; G=Funzione d&apos;ambiente (che mod. variabili); X=funzione globale/estesa (che lavora sugli oggetti) ; E=formula(=espressione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pr_tipo { get; set; } = null!;

    /// <summary>
    /// Testo della procedura (formula/funzione)
    /// </summary>
    [Unicode(false)]
    public string pr_testo { get; set; } = null!;

    /// <summary>
    /// E&apos; uno script in vb.net ? N=vbscript S=vbnet
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pr_scriptnet { get; set; } = null!;
}
