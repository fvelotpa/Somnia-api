using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codappa")]
[Table("tabappa")]
public partial class tabappa
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice appalto/contratto
    /// </summary>
    [Key]
    public int tb_codappa { get; set; }

    /// <summary>
    /// Descrizione appalto/contratto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desappa { get; set; }

    /// <summary>
    /// Identificativo CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_idcig { get; set; }

    /// <summary>
    /// Identificativo CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_idcup { get; set; }

    /// <summary>
    /// Riferimento ordine
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_riford { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_importo { get; set; }

    /// <summary>
    /// Data richiesta, solo scopo informativo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dataric { get; set; }

    /// <summary>
    /// Data inizio validità, controllato in sede di attribuzione sulla base del documento/ordine a cui viene associata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datainival { get; set; }

    /// <summary>
    /// Data fine validità, controllato in sede di attribuzione sulla base del documento/ordine a cui viene associata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datafinval { get; set; }

    /// <summary>
    /// Chiuso S = sì, N = no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_chiuso { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Codice conto C/F a cui è associato l&apos;appalto
    /// </summary>
    public int tb_conto { get; set; }

    /// <summary>
    /// Codice destinazione diversa, 0 se non impostato o se non collegato a nessun conto
    /// </summary>
    public int tb_coddesdiv { get; set; }

    /// <summary>
    /// Descrizione interna
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desint { get; set; }

    /// <summary>
    /// Altri dati combo, NM=normale, CO=dati contratto, CV=dati convenzione, DR=dati ricezione, DS=dati SAL
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_adati { get; set; } = null!;

    /// <summary>
    /// Data solo informativo, abilitato se ap_adati= CO (dati contratto), CV(dati convenzione), DR(dati ricezione) 
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_data { get; set; }

    /// <summary>
    /// ID Documento solo informativo, abilitato se ap_adati= CO (dati contratto), CV(dati convenzione), DR(dati ricezione) 
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_iddocu { get; set; }

    /// <summary>
    /// Fase SAL solo informativo, abilitato se ap_adati=DS(dati SAL)
    /// </summary>
    public short tb_fassal { get; set; }

    /// <summary>
    /// Commessa/convenzione (per fattura elettronica)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_commconv { get; set; }

    /// <summary>
    /// Commessa/Convenzione altri dati (per fattura elettronica)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_commconv2 { get; set; }

    /// <summary>
    /// Data ordine PA/appalto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datord { get; set; }
}
