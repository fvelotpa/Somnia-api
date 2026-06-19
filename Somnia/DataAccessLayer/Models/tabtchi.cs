using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipi chiamata (CAS)
/// </summary>
[PrimaryKey("tb_codtchi", "codditt")]
[Table("tabtchi")]
public partial class tabtchi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo chiamata (max 9999)
    /// </summary>
    [Key]
    public short tb_codtchi { get; set; }

    /// <summary>
    /// Descrizione tipo chiamta
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_destchi { get; set; } = null!;

    /// <summary>
    /// aggiorna data ultima manutenzione su parco installato (in chius. intervento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aggman1 { get; set; } = null!;

    /// <summary>
    /// aggiorna data ultima manutenzione su parco installato (in chius. intervento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aggman2 { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga RICAMBI blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn. (.=no off/no costi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoadderi { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga ORE MANODOP blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn. (.=no off/no costi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddeo { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga RIMB.KM blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddek { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga DIR.CHIAM blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddec { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga VITTO blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddev { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga HOTEL-ALLOGGIO blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddeh { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga PEDAGGI blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddep { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga TRASPORTI blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddet { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga FORFAITSPESE blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddef { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga CARBURANTE blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddeb { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga ALTRO1 blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoaddea { get; set; } = null!;

    /// <summary>
    /// Tipo addebito riga ALTRO2 blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoadded { get; set; } = null!;

    /// <summary>
    /// Cod. articolo descrittivo per offerte ricambi (in alternativa a D )
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartri { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe manodopera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codarto { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe rimb. kilometrico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartk { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe diritto di chiamata
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartc { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe vitto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartv { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe hotel-alloggio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codarth { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe pedaggi
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartp { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe trasporti
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartt { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe forfait spese
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartf { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe carburante
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartb { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe altro 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codarta { get; set; } = null!;

    /// <summary>
    /// Cod. articolo per righe altro 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartd { get; set; } = null!;

    /// <summary>
    /// descr. attività (sintetica)  per attprevc 1.o record della chiamata
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_apoggetto { get; set; } = null!;

    /// <summary>
    /// Cod. tipo attività (per attprevc 1.o record)
    /// </summary>
    public short tb_apcodtaco { get; set; }

    /// <summary>
    /// obbliga aggiornamento contatori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aggcont { get; set; } = null!;

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short tb_listino { get; set; }

    /// <summary>
    /// Status proposto per attività create (N= non fatturare, S= da fatturare, I= in attesa di informazioni, A= da analizzare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_statusfatt { get; set; } = null!;
}
