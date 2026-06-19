using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "dd_tippro", "dd_protoca", "dd_protanno", "dd_protocn", "dd_progr")]
[Table("destdocpr")]
public partial class destdocpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo di protocollo E = posta in entrata U =  posta in uscita
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string dd_tippro { get; set; } = null!;

    /// <summary>
    /// Serie alfanumerica
    /// </summary>
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string dd_protoca { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short dd_protanno { get; set; }

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int dd_protocn { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int dd_progr { get; set; }

    /// <summary>
    /// Tipo di invio (E=e-mail, F=fax, W=winfax, C=corriere, L=lettera, R=raccomandata, M= racc. a mano, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_tipinv { get; set; } = null!;

    /// <summary>
    /// Tipo destinatario (I=interno, E=esterno, N=non codificato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_tipdest { get; set; } = null!;

    /// <summary>
    /// Tipo soggetto (P=primario, C=per conoscenza)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_tipsog { get; set; } = null!;

    /// <summary>
    /// Cod. conto di anagra
    /// </summary>
    public int dd_conto { get; set; }

    /// <summary>
    /// Cod. progressivo di organig
    /// </summary>
    public int dd_orprog { get; set; }

    /// <summary>
    /// Descrizione del destinatario se non codificato
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dd_descr { get; set; }
}
